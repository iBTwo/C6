<script setup>
import { ref, onMounted, onUpdated } from 'vue'
import axios from 'axios'

const API_URL = 'http://localhost:5138/api/products'

const products = ref([])
const form = ref({ name: '', price: null })
const message = ref('')
const messageType = ref('')

onMounted(async () => {
  try {
    const res = await axios.get(API_URL)
    products.value = res.data
  } catch {
    message.value = 'Failed to load products.'
    messageType.value = 'error'
  }
})

onUpdated(() => {
  console.log('Product list updated. Count:', products.value.length)
})

async function addProduct() {
  message.value = ''
  messageType.value = ''

  if (!form.value.name.trim()) {
    message.value = 'Product name is required.'
    messageType.value = 'error'
    return
  }
  if (!form.value.price || form.value.price <= 0) {
    message.value = 'Price must be greater than 0.'
    messageType.value = 'error'
    return
  }

  try {
    const res = await axios.post(API_URL, {
      name: form.value.name,
      price: Number(form.value.price)
    })
    products.value = res.data.products
    message.value = res.data.message
    messageType.value = 'success'
    form.value.name = ''
    form.value.price = null
  } catch (err) {
    if (err.response && err.response.data) {
      message.value = err.response.data.message || 'Failed to add product.'
    } else {
      message.value = 'Server error. Please try again later.'
    }
    messageType.value = 'error'
  }
}

function formatPrice(price) {
  return new Intl.NumberFormat('vi-VN').format(price) + ' VND'
}
</script>

<template>
  <div class="container">
    <h2>Product Management</h2>

    <div v-if="message" :class="['alert', messageType]">
      {{ message }}
    </div>

    <form @submit.prevent="addProduct" class="add-form">
      <h3>Add New Product</h3>
      <div class="form-row">
        <input v-model="form.name" type="text" placeholder="Product name" />
        <input v-model.number="form.price" type="number" placeholder="Price" />
        <button type="submit">Add</button>
      </div>
    </form>

    <table>
      <thead>
        <tr>
          <th>ID</th>
          <th>Name</th>
          <th>Price</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="product in products" :key="product.id">
          <td>{{ product.id }}</td>
          <td>{{ product.name }}</td>
          <td>{{ formatPrice(product.price) }}</td>
        </tr>
        <tr v-if="products.length === 0">
          <td colspan="3" class="empty">No products found.</td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<style scoped>
.container {
  max-width: 600px;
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

h3 {
  margin: 0 0 12px;
  color: #555;
  font-size: 16px;
}

.add-form {
  margin-bottom: 24px;
  padding: 16px;
  background: #f9f9f9;
  border-radius: 6px;
}

.form-row {
  display: flex;
  gap: 10px;
}

.form-row input {
  flex: 1;
  padding: 10px;
  border: 1px solid #ccc;
  border-radius: 4px;
  font-size: 14px;
}

.form-row input:focus {
  outline: none;
  border-color: #42b883;
}

.form-row button {
  padding: 10px 20px;
  background-color: #42b883;
  color: white;
  border: none;
  border-radius: 4px;
  font-size: 14px;
  cursor: pointer;
  white-space: nowrap;
}

.form-row button:hover {
  background-color: #38a373;
}

table {
  width: 100%;
  border-collapse: collapse;
}

thead {
  background: #42b883;
  color: white;
}

th, td {
  padding: 10px 14px;
  text-align: left;
  border-bottom: 1px solid #eee;
}

tbody tr:hover {
  background: #f5f5f5;
}

.empty {
  text-align: center;
  color: #999;
  padding: 20px;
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
