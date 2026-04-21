<template>
  <div class="card">
    <h2>Tạo đơn hàng mới</h2>

    <div v-if="message" :class="['message', messageType === 'success' ? 'message-success' : 'message-error']">
      {{ message }}
    </div>

    <div class="form-group">
      <label>Tên khách hàng</label>
      <input v-model="customerName" placeholder="Nhập tên khách hàng" />
    </div>

    <h3 style="margin-bottom: 10px;">Danh sách sản phẩm</h3>
    <table>
      <thead>
        <tr>
          <th>Product ID</th>
          <th>Số lượng</th>
          <th>Đơn giá</th>
          <th>Thành tiền</th>
          <th></th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="(item, index) in items" :key="index">
          <td><input v-model.number="item.productId" type="number" min="1" placeholder="ID" /></td>
          <td><input v-model.number="item.quantity" type="number" min="1" placeholder="Số lượng" /></td>
          <td><input v-model.number="item.price" type="number" min="0" placeholder="Giá" /></td>
          <td>{{ formatCurrency(item.quantity * item.price) }}</td>
          <td>
            <button class="btn btn-danger btn-sm" @click="removeItem(index)" :disabled="items.length <= 1">Xóa</button>
          </td>
        </tr>
      </tbody>
    </table>

    <div class="total-row">
      Tổng tiền: {{ formatCurrency(totalPrice) }}
    </div>

    <div class="actions">
      <button class="btn btn-primary" @click="addItem">+ Thêm sản phẩm</button>
      <button class="btn btn-success" @click="submitOrder">Đặt hàng</button>
    </div>
  </div>
</template>

<script>
import axios from 'axios'

const API_URL = 'https://localhost:7226/api/orders'

export default {
  emits: ['order-created'],
  data() {
    return {
      customerName: '',
      items: [{ productId: null, quantity: null, price: null }],
      message: '',
      messageType: ''
    }
  },
  computed: {
    totalPrice() {
      return this.items.reduce((sum, item) => {
        return sum + (item.quantity || 0) * (item.price || 0)
      }, 0)
    }
  },
  methods: {
    addItem() {
      this.items.push({ productId: null, quantity: null, price: null })
    },
    removeItem(index) {
      this.items.splice(index, 1)
    },
    formatCurrency(value) {
      return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(value || 0)
    },
    async submitOrder() {
      this.message = ''

      if (!this.customerName.trim()) {
        this.message = 'Vui lòng nhập tên khách hàng.'
        this.messageType = 'error'
        return
      }

      for (let i = 0; i < this.items.length; i++) {
        const item = this.items[i]
        if (!item.productId || item.productId <= 0) {
          this.message = `Sản phẩm #${i + 1}: Product ID phải lớn hơn 0.`
          this.messageType = 'error'
          return
        }
        if (!item.quantity || item.quantity <= 0) {
          this.message = `Sản phẩm #${i + 1}: Số lượng phải lớn hơn 0.`
          this.messageType = 'error'
          return
        }
      }

      const order = {
        customerName: this.customerName,
        items: this.items.map(item => ({
          productId: item.productId,
          quantity: item.quantity
        }))
      }

      try {
        await axios.post(API_URL, order)
        this.message = 'Đặt hàng thành công!'
        this.messageType = 'success'
        this.customerName = ''
        this.items = [{ productId: null, quantity: null, price: null }]
        this.$emit('order-created')
      } catch (error) {
        this.message = error.response?.data || 'Đặt hàng thất bại.'
        this.messageType = 'error'
      }
    }
  }
}
</script>
