<script setup>
import { ref, computed, onMounted } from 'vue'
import axios from 'axios'

const API = 'https://localhost:7211/api'

const products = ref([])
const cart = ref([])
const message = ref('')
const messageType = ref('')

const cartTotal = computed(() =>
  cart.value.reduce((sum, item) => sum + item.total, 0)
)

onMounted(async () => {
  try {
    const [prodRes, cartRes] = await Promise.all([
      axios.get(`${API}/products`),
      axios.get(`${API}/cart`)
    ])
    products.value = prodRes.data
    cart.value = cartRes.data
  } catch {
    message.value = 'Failed to load data.'
    messageType.value = 'error'
  }
})

async function addToCart(productId) {
  message.value = ''
  try {
    const res = await axios.post(`${API}/cart`, { productId, quantity: 1 })
    cart.value = res.data.cart
    message.value = res.data.message
    messageType.value = 'success'
  } catch (err) {
    message.value = err.response?.data?.message || 'Failed to add to cart.'
    messageType.value = 'error'
  }
}

async function removeFromCart(id) {
  message.value = ''
  try {
    const res = await axios.delete(`${API}/cart/${id}`)
    cart.value = res.data.cart
    message.value = res.data.message
    messageType.value = 'success'
  } catch (err) {
    message.value = err.response?.data?.message || 'Failed to remove item.'
    messageType.value = 'error'
  }
}

function formatPrice(price) {
  return new Intl.NumberFormat('vi-VN').format(price) + ' VND'
}
</script>

<template>
  <div class="container">
    <h2>Shopping Cart</h2>

    <div v-if="message" :class="['alert', messageType]">
      {{ message }}
    </div>

    <div class="section">
      <h3>Products</h3>
      <table>
        <thead>
          <tr>
            <th>Name</th>
            <th>Price</th>
            <th></th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="product in products" :key="product.id">
            <td>{{ product.name }}</td>
            <td>{{ formatPrice(product.price) }}</td>
            <td>
              <button class="btn-add" @click="addToCart(product.id)">Add to Cart</button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>

    <div class="section">
      <h3>Cart</h3>
      <table v-if="cart.length > 0">
        <thead>
          <tr>
            <th>Product</th>
            <th>Price</th>
            <th>Qty</th>
            <th>Total</th>
            <th></th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="item in cart" :key="item.id">
            <td>{{ item.productName }}</td>
            <td>{{ formatPrice(item.productPrice) }}</td>
            <td>{{ item.quantity }}</td>
            <td>{{ formatPrice(item.total) }}</td>
            <td>
              <button class="btn-remove" @click="removeFromCart(item.id)">Remove</button>
            </td>
          </tr>
        </tbody>
        <tfoot>
          <tr>
            <td colspan="3"><strong>Tổng tiền</strong></td>
            <td colspan="2"><strong>{{ formatPrice(cartTotal) }}</strong></td>
          </tr>
        </tfoot>
      </table>
      <p v-else class="empty">Cart is empty.</p>
    </div>
  </div>
</template>

<style scoped>
.container {
  max-width: 700px;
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
}

.section {
  margin-bottom: 28px;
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

tfoot td {
  border-top: 2px solid #42b883;
  padding-top: 12px;
}

tbody tr:hover {
  background: #f5f5f5;
}

.btn-add {
  padding: 6px 14px;
  background-color: #42b883;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 13px;
}

.btn-add:hover {
  background-color: #38a373;
}

.btn-remove {
  padding: 6px 14px;
  background-color: #e74c3c;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 13px;
}

.btn-remove:hover {
  background-color: #c0392b;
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
