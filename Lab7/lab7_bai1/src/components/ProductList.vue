<script setup>
import { ref, onMounted } from 'vue'
import axios from 'axios'

const API_URL = 'http://localhost:5186/api/products'

const products = ref([])
const form = ref({ name: '', price: '', category: '' })
const editingId = ref(null)
const showModal = ref(false)

async function fetchProducts() {
  const res = await axios.get(API_URL)
  products.value = res.data
}

function openAddModal() {
  editingId.value = null
  form.value = { name: '', price: '', category: '' }
  showModal.value = true
}

function openEditModal(product) {
  editingId.value = product.id
  form.value = {
    name: product.name,
    price: product.price,
    category: product.category
  }
  showModal.value = true
}

function closeModal() {
  showModal.value = false
  form.value = { name: '', price: '', category: '' }
  editingId.value = null
}

async function submitForm() {
  if (editingId.value) {
    await axios.put(`${API_URL}/${editingId.value}`, {
      name: form.value.name,
      price: Number(form.value.price),
      category: form.value.category
    })
  } else {
    await axios.post(API_URL, {
      name: form.value.name,
      price: Number(form.value.price),
      category: form.value.category
    })
  }
  closeModal()
  await fetchProducts()
  if (!editingId.value) {
    products.value.reverse()
  }
}

async function deleteProduct(id) {
  if (confirm('Bạn có chắc muốn xóa sản phẩm này?')) {
    await axios.delete(`${API_URL}/${id}`)
    await fetchProducts()
  }
}

function formatPrice(price) {
  return new Intl.NumberFormat('vi-VN').format(price) + ' đ'
}

onMounted(fetchProducts)
</script>

<template>
  <!-- Nút thêm sản phẩm -->
  <div class="toolbar">
    <button class="btn btn-primary" @click="openAddModal">+ Thêm sản phẩm</button>
  </div>

  <!-- Danh sách sản phẩm -->
  <div class="product-table">
    <table>
      <thead>
        <tr>
          <th>ID</th>
          <th>Tên sản phẩm</th>
          <th>Giá</th>
          <th>Danh mục</th>
          <th>Hành động</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="product in products" :key="product.id">
          <td>{{ product.id }}</td>
          <td>{{ product.name }}</td>
          <td class="price">{{ formatPrice(product.price) }}</td>
          <td>{{ product.category }}</td>
          <td class="actions">
            <button class="btn btn-warning" @click="openEditModal(product)">Sửa</button>
            <button class="btn btn-danger" @click="deleteProduct(product.id)">Xóa</button>
          </td>
        </tr>
      </tbody>
    </table>
  </div>

  <!-- Modal -->
  <div v-if="showModal" class="modal-overlay" @click.self="closeModal">
    <div class="modal">
      <div class="modal-header">
        <h2>{{ editingId ? 'Sửa sản phẩm' : 'Thêm sản phẩm' }}</h2>
        <button class="modal-close" @click="closeModal">&times;</button>
      </div>
      <form @submit.prevent="submitForm">
        <div class="form-group">
          <label>Tên sản phẩm</label>
          <input v-model="form.name" placeholder="Nhập tên sản phẩm" required />
        </div>
        <div class="form-group">
          <label>Giá</label>
          <input v-model="form.price" type="number" placeholder="Nhập giá" required />
        </div>
        <div class="form-group">
          <label>Danh mục</label>
          <input v-model="form.category" placeholder="Nhập danh mục" required />
        </div>
        <div class="form-actions">
          <button type="submit" class="btn" :class="editingId ? 'btn-warning' : 'btn-primary'">
            {{ editingId ? 'Cập nhật' : 'Thêm mới' }}
          </button>
          <button type="button" class="btn btn-secondary" @click="closeModal">Hủy</button>
        </div>
      </form>
    </div>
  </div>
</template>
