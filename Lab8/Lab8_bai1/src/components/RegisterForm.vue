<script setup>
import { reactive, computed } from 'vue'
import useVuelidate from '@vuelidate/core'
import { required, email, minLength, between, helpers } from '@vuelidate/validators'
import axios from 'axios'

const form = reactive({
  name: '',
  email: '',
  age: null
})

const serverMessage = reactive({
  text: '',
  type: ''
})

const serverErrors = reactive({})

const rules = computed(() => ({
  name: {
    required: helpers.withMessage('Name is required.', required),
    minLength: helpers.withMessage('Name must be at least 3 characters.', minLength(3))
  },
  email: {
    required: helpers.withMessage('Email is required.', required),
    email: helpers.withMessage('Invalid email format.', email)
  },
  age: {
    required: helpers.withMessage('Age is required.', required),
    between: helpers.withMessage('Age must be between 18 and 100.', between(18, 100))
  }
}))

const v$ = useVuelidate(rules, form)

async function submitForm() {
  serverMessage.text = ''
  serverMessage.type = ''
  Object.keys(serverErrors).forEach(k => delete serverErrors[k])

  const isValid = await v$.value.$validate()
  if (!isValid) return

  try {
    const res = await axios.post('https://localhost:7123/api/register', {
      name: form.name,
      email: form.email,
      age: Number(form.age)
    })
    serverMessage.text = res.data.message
    serverMessage.type = 'success'

    form.name = ''
    form.email = ''
    form.age = null
    v$.value.$reset()
  } catch (err) {
    if (err.response && err.response.status === 400) {
      serverMessage.text = err.response.data.message || 'Validation failed.'
      serverMessage.type = 'error'
      if (err.response.data.errors) {
        Object.assign(serverErrors, err.response.data.errors)
      }
    } else {
      serverMessage.text = 'Server error. Please try again later.'
      serverMessage.type = 'error'
    }
  }
}
</script>

<template>
  <div class="container">
    <h2>User Registration</h2>

    <div v-if="serverMessage.text" :class="['alert', serverMessage.type]">
      {{ serverMessage.text }}
    </div>

    <form @submit.prevent="submitForm">
      <div class="form-group">
        <label for="name">Name</label>
        <input id="name" v-model="form.name" type="text" :class="{ 'input-error': v$.name.$error }" />
        <span v-for="error in v$.name.$errors" :key="error.$uid" class="error">
          {{ error.$message }}
        </span>
        <span v-if="serverErrors.Name" class="error">
          {{ serverErrors.Name.join(', ') }}
        </span>
      </div>

      <div class="form-group">
        <label for="email">Email</label>
        <input id="email" v-model="form.email" type="text" :class="{ 'input-error': v$.email.$error }" />
        <span v-for="error in v$.email.$errors" :key="error.$uid" class="error">
          {{ error.$message }}
        </span>
        <span v-if="serverErrors.Email" class="error">
          {{ serverErrors.Email.join(', ') }}
        </span>
      </div>

      <div class="form-group">
        <label for="age">Age</label>
        <input id="age" v-model.number="form.age" type="number" :class="{ 'input-error': v$.age.$error }" />
        <span v-for="error in v$.age.$errors" :key="error.$uid" class="error">
          {{ error.$message }}
        </span>
        <span v-if="serverErrors.Age" class="error">
          {{ serverErrors.Age.join(', ') }}
        </span>
      </div>

      <button type="submit">Register</button>
    </form>
  </div>
</template>

<style scoped>
.container {
  max-width: 450px;
  margin: 40px auto;
  padding: 30px;
  border: 1px solid #ddd;
  border-radius: 8px;
  font-family: Arial, sans-serif;
}

h2 {
  text-align: center;
  margin-bottom: 20px;
  color: #333;
}

.form-group {
  margin-bottom: 16px;
}

label {
  display: block;
  margin-bottom: 6px;
  font-weight: bold;
  color: #555;
}

input {
  width: 100%;
  padding: 10px;
  border: 1px solid #ccc;
  border-radius: 4px;
  font-size: 14px;
  box-sizing: border-box;
}

input:focus {
  outline: none;
  border-color: #42b883;
}

.input-error {
  border-color: #e74c3c;
}

.error {
  display: block;
  color: #e74c3c;
  font-size: 13px;
  margin-top: 4px;
}

button {
  width: 100%;
  padding: 12px;
  background-color: #42b883;
  color: white;
  border: none;
  border-radius: 4px;
  font-size: 16px;
  cursor: pointer;
}

button:hover {
  background-color: #38a373;
}

.alert {
  padding: 12px;
  border-radius: 4px;
  margin-bottom: 16px;
  text-align: center;
}

.alert.success {
  background-color: #d4edda;
  color: #155724;
  border: 1px solid #c3e6cb;
}

.alert.error {
  background-color: #f8d7da;
  color: #721c24;
  border: 1px solid #f5c6cb;
}
</style>
