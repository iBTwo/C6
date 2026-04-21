<template>
  <div class="card">
    <h2>Danh sách đơn hàng</h2>

    <p v-if="loading">Đang tải...</p>
    <p v-else-if="orders.length === 0">Chưa có đơn hàng nào.</p>

    <div v-for="order in orders" :key="order.id" class="order-list-item">
      <div class="order-header">
        <strong>Đơn #{{ order.id }} - {{ order.customerName }}</strong>
        <span>{{ formatDate(order.orderDate) }}</span>
      </div>
      <table>
        <thead>
          <tr>
            <th>Product ID</th>
            <th>Số lượng</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="item in order.items" :key="item.id">
            <td>{{ item.productId }}</td>
            <td>{{ item.quantity }}</td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>

<script>
import axios from 'axios'

const API_URL = 'https://localhost:7226/api/orders'

export default {
  data() {
    return {
      orders: [],
      loading: false
    }
  },
  mounted() {
    this.fetchOrders()
  },
  methods: {
    async fetchOrders() {
      this.loading = true
      try {
        const response = await axios.get(API_URL)
        this.orders = response.data
      } catch (error) {
        console.error('Lỗi khi tải đơn hàng:', error)
      } finally {
        this.loading = false
      }
    },
    formatDate(dateStr) {
      return new Date(dateStr).toLocaleDateString('vi-VN')
    }
  }
}
</script>
