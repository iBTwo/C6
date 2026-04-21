<script setup>
import { ref, onMounted } from 'vue'
import axios from 'axios'

const posts = ref([])
const isLoading = ref(true)
const error = ref(null)

async function WorkspacePosts() {
  isLoading.value = true
  error.value = null
  try {
    const response = await axios.get('https://jsonplaceholder.typicode.com/posts')
    posts.value = response.data
  } catch (err) {
    console.error('Lỗi khi tải bài viết:', err)
    error.value = 'Không thể tải danh sách bài viết. Vui lòng thử lại sau.'
  } finally {
    isLoading.value = false
  }
}

onMounted(() => {
  WorkspacePosts()
})
</script>

<template>
  <div class="container">
    <h1 class="title">Danh sách Bài viết</h1>

    <div v-if="isLoading" class="loading">
      Đang tải dữ liệu...
    </div>

    <div v-else-if="error" class="error">
      <p>{{ error }}</p>
      <button class="retry-btn" @click="WorkspacePosts">Thử lại</button>
    </div>

    <div v-else-if="posts.length === 0" class="empty">
      Không có bài viết nào.
    </div>

    <div v-else class="post-list">
      <div v-for="post in posts" :key="post.id" class="post-card">
        <div class="post-id">#{{ post.id }}</div>
        <h2 class="post-title">{{ post.title }}</h2>
        <p class="post-body">{{ post.body }}</p>
      </div>
    </div>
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
  background-color: #f0f2f5;
  color: #333;
}

.container {
  max-width: 800px;
  margin: 0 auto;
  padding: 32px 16px;
}

.title {
  text-align: center;
  font-size: 28px;
  color: #1a1a2e;
  margin-bottom: 32px;
  padding-bottom: 12px;
  border-bottom: 3px solid #4361ee;
}

.loading {
  text-align: center;
  font-size: 18px;
  color: #666;
  padding: 40px 0;
}

.error {
  text-align: center;
  background-color: #ffe0e0;
  color: #c0392b;
  padding: 24px;
  border-radius: 8px;
  border: 1px solid #e74c3c;
}

.retry-btn {
  margin-top: 12px;
  padding: 8px 24px;
  background-color: #e74c3c;
  color: #fff;
  border: none;
  border-radius: 6px;
  font-size: 14px;
  cursor: pointer;
  transition: background-color 0.2s;
}

.retry-btn:hover {
  background-color: #c0392b;
}

.empty {
  text-align: center;
  font-size: 18px;
  color: #999;
  padding: 40px 0;
}

.post-list {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.post-card {
  background-color: #fff;
  border-radius: 10px;
  padding: 20px 24px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.08);
  transition: box-shadow 0.2s;
  position: relative;
}

.post-card:hover {
  box-shadow: 0 4px 16px rgba(0, 0, 0, 0.14);
}

.post-id {
  position: absolute;
  top: 16px;
  right: 20px;
  font-size: 13px;
  font-weight: 600;
  color: #4361ee;
  background-color: #eef1ff;
  padding: 2px 10px;
  border-radius: 12px;
}

.post-title {
  font-size: 18px;
  color: #1a1a2e;
  margin-bottom: 10px;
  padding-right: 50px;
  text-transform: capitalize;
}

.post-body {
  font-size: 14px;
  color: #555;
  line-height: 1.6;
}
</style>
