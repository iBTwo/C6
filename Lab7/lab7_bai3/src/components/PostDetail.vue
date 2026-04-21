<template>
  <div class="card main-content">
    <div v-if="!postId" class="empty-state">
      <p>Chọn một bài viết bên trái để xem comments.</p>
    </div>

    <div v-else>
      <h2 class="post-title">Comments - Post #{{ postId }}</h2>

      <p v-if="loading">Đang tải comments...</p>

      <div v-else>
        <p v-if="comments.length === 0" style="color: #999; margin-bottom: 16px;">Chưa có comment nào.</p>

        <div v-for="comment in comments" :key="comment.id" class="comment-item">
          <div class="comment-author">{{ comment.author }}</div>
          <div class="comment-text">{{ comment.text }}</div>
        </div>
      </div>

      <!-- Form thêm comment -->
      <div style="margin-top: 24px; padding-top: 16px; border-top: 1px solid #eee;">
        <h3 style="margin-bottom: 12px;">Thêm comment</h3>

        <div v-if="message" :class="['message', messageType === 'success' ? 'message-success' : 'message-error']">
          {{ message }}
        </div>

        <div class="form-group">
          <label>Tác giả</label>
          <input v-model="author" placeholder="Nhập tên tác giả" />
        </div>

        <div class="form-group">
          <label>Nội dung</label>
          <textarea v-model="text" placeholder="Nhập nội dung comment"></textarea>
        </div>

        <button class="btn btn-primary" @click="submitComment">Gửi comment</button>
      </div>
    </div>
  </div>
</template>

<script>
import axios from 'axios'

const API_URL = 'https://localhost:7121/api/posts'

export default {
  props: ['postId'],
  data() {
    return {
      comments: [],
      loading: false,
      author: '',
      text: '',
      message: '',
      messageType: ''
    }
  },
  watch: {
    postId(newId) {
      if (newId) {
        this.fetchComments(newId)
        this.resetForm()
      }
    }
  },
  mounted() {
    if (this.postId) {
      this.fetchComments(this.postId)
    }
  },
  methods: {
    async fetchComments(id) {
      this.loading = true
      try {
        const response = await axios.get(`${API_URL}/${id}/comments`)
        this.comments = response.data
      } catch (error) {
        console.error('Lỗi khi tải comments:', error)
        this.comments = []
      } finally {
        this.loading = false
      }
    },
    resetForm() {
      this.author = ''
      this.text = ''
      this.message = ''
      this.messageType = ''
    },
    async submitComment() {
      this.message = ''

      if (!this.author.trim()) {
        this.message = 'Tên tác giả không được để trống.'
        this.messageType = 'error'
        return
      }

      if (!this.text.trim()) {
        this.message = 'Nội dung comment không được để trống.'
        this.messageType = 'error'
        return
      }

      try {
        await axios.post(`${API_URL}/${this.postId}/comments`, {
          author: this.author,
          text: this.text
        })
        this.message = 'Thêm comment thành công!'
        this.messageType = 'success'
        this.author = ''
        this.text = ''
        this.fetchComments(this.postId)
      } catch (error) {
        this.message = error.response?.data || 'Thêm comment thất bại.'
        this.messageType = 'error'
      }
    }
  }
}
</script>
