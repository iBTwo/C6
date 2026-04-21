<script setup>
import { ref, onMounted, computed } from 'vue'
import axios from 'axios'
import UserCard from './components/UserCard.vue'

const users = ref([])
const isLoading = ref(true)
const error = ref(null)
const currentPage = ref(1)
const totalPages = ref(1)
const searchTerm = ref('')

const filteredUsers = computed(() => {
  const term = searchTerm.value.toLowerCase()
  if (!term) return users.value
  return users.value.filter(user =>
    user.first_name.toLowerCase().includes(term) ||
    user.last_name.toLowerCase().includes(term) ||
    user.email.toLowerCase().includes(term)
  )
})

async function fetchUsers(page) {
  isLoading.value = true
  error.value = null
  try {
    const response = await axios.get(`https://reqres.in/api/users?page=${page}`, {
      headers: {
        'x-api-key': 'pro_549e588fe03b2a2d85dc5f2485d944a3be26cc77ee89c047cbc75d6549c19bee'
      }
    })
    users.value = response.data.data
    currentPage.value = response.data.page
    totalPages.value = response.data.total_pages
  } catch (err) {
    error.value = 'Không thể tải dữ liệu người dùng. Vui lòng thử lại sau.'
    console.error('Error fetching users:', err)
  } finally {
    isLoading.value = false
  }
}

function goToNextPage() {
  if (currentPage.value < totalPages.value) {
    fetchUsers(currentPage.value + 1)
  }
}

function goToPrevPage() {
  if (currentPage.value > 1) {
    fetchUsers(currentPage.value - 1)
  }
}

onMounted(() => {
  fetchUsers(currentPage.value)
})
</script>

<template>
  <div id="app">
    <h1>Danh sách Người dùng</h1>

    <div class="search-box">
      <input
        type="text"
        v-model="searchTerm"
        placeholder="Tìm kiếm theo tên hoặc email..."
      />
    </div>

    <div v-if="isLoading" class="loading">Đang tải dữ liệu...</div>

    <div v-else-if="error" class="error">{{ error }}</div>

    <template v-else>
      <div v-if="filteredUsers.length === 0" class="no-results">
        Không tìm thấy người dùng phù hợp.
      </div>

      <div class="user-grid">
        <UserCard
          v-for="user in filteredUsers"
          :user="user"
          :key="user.id"
        />
      </div>

      <div class="pagination">
        <button
          @click="goToPrevPage"
          :disabled="currentPage === 1"
        >
          Trang trước
        </button>

        <span class="page-info">Trang {{ currentPage }} / {{ totalPages }}</span>

        <button
          @click="goToNextPage"
          :disabled="currentPage === totalPages"
        >
          Trang sau
        </button>
      </div>
    </template>
  </div>
</template>

<style>
* {
  margin: 0;
  padding: 0;
  box-sizing: border-box;
}

body {
  font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
  background: #f0f2f5;
  min-height: 100vh;
}

#app {
  max-width: 900px;
  margin: 0 auto;
  padding: 40px 20px;
}

h1 {
  text-align: center;
  color: #2c3e50;
  margin-bottom: 24px;
  font-size: 2rem;
}

.search-box {
  margin-bottom: 24px;
  display: flex;
  justify-content: center;
}

.search-box input {
  width: 100%;
  max-width: 500px;
  padding: 12px 20px;
  font-size: 1rem;
  border: 2px solid #ddd;
  border-radius: 8px;
  outline: none;
  transition: border-color 0.2s;
}

.search-box input:focus {
  border-color: #42b883;
}

.loading {
  text-align: center;
  font-size: 1.2rem;
  color: #666;
  padding: 40px 0;
}

.error {
  text-align: center;
  color: #e74c3c;
  background: #fdecea;
  padding: 16px;
  border-radius: 8px;
  font-size: 1rem;
}

.no-results {
  text-align: center;
  color: #999;
  padding: 40px 0;
  font-size: 1.1rem;
}

.user-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(220px, 1fr));
  gap: 20px;
  margin-bottom: 32px;
}

.pagination {
  display: flex;
  justify-content: center;
  align-items: center;
  gap: 16px;
}

.pagination button {
  padding: 10px 24px;
  font-size: 0.95rem;
  border: none;
  border-radius: 8px;
  background: #42b883;
  color: white;
  cursor: pointer;
  transition: background 0.2s, opacity 0.2s;
}

.pagination button:hover:not(:disabled) {
  background: #38a076;
}

.pagination button:disabled {
  opacity: 0.4;
  cursor: not-allowed;
}

.page-info {
  font-size: 1rem;
  color: #2c3e50;
  font-weight: 600;
}
</style>
