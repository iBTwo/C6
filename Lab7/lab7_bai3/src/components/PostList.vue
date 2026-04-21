<template>
  <div class="card sidebar">
    <h2>Danh sách bài viết</h2>
    <p v-if="loading">Đang tải...</p>
    <div
      v-for="post in posts"
      :key="post.id"
      :class="['post-item', { active: selectedId === post.id }]"
      @click="$emit('select', post.id)"
    >
      <h4>{{ post.title }}</h4>
      <p>{{ post.content.substring(0, 50) }}...</p>
    </div>
  </div>
</template>

<script>
import axios from 'axios'

const API_URL = 'https://localhost:7121/api/posts'

export default {
  props: ['selectedId'],
  emits: ['select'],
  data() {
    return {
      posts: [],
      loading: false
    }
  },
  mounted() {
    this.fetchPosts()
  },
  methods: {
    async fetchPosts() {
      this.loading = true
      try {
        const response = await axios.get(API_URL)
        this.posts = response.data
      } catch (error) {
        console.error('Lỗi khi tải bài viết:', error)
      } finally {
        this.loading = false
      }
    }
  }
}
</script>
