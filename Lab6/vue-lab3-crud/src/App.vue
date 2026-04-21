<script setup>
import { ref, reactive, onMounted } from 'vue'
import axios from 'axios'

// Request interceptor - logs URL before sending
axios.interceptors.request.use(config => {
  console.log('Sending request to:', config.url)
  return config
})

const API_URL = 'https://jsonplaceholder.typicode.com'

// State
const posts = ref([])
const comments = reactive({})
const selectedPostId = ref(null)
const deletingPostId = ref(null)

const isLoadingPosts = ref(false)
const isLoadingComments = ref(false)
const isDeleting = ref(false)
const isAdding = ref(false)

const error = reactive({
  posts: null,
  comments: null,
  delete: null,
  add: null
})

const newPostTitle = ref('')
const newPostBody = ref('')

// Comment CRUD state
const newCommentName = reactive({})
const newCommentBody = reactive({})
const isAddingComment = ref(false)
const addingCommentPostId = ref(null)
const deletingCommentId = ref(null)
const editingCommentId = ref(null)
const editCommentName = ref('')
const editCommentBody = ref('')
const isSavingComment = ref(false)

// Fetch all posts
async function fetchPosts() {
  isLoadingPosts.value = true
  error.posts = null
  try {
    const response = await axios.get(`${API_URL}/posts`)
    posts.value = response.data
  } catch (err) {
    error.posts = 'Không thể tải danh sách bài viết. Vui lòng thử lại.'
    console.error('fetchPosts error:', err)
  } finally {
    isLoadingPosts.value = false
  }
}

// Fetch comments for a specific post
async function fetchComments(postId) {
  selectedPostId.value = postId
  // Only fetch if not already cached
  if (comments[postId]) return

  isLoadingComments.value = true
  error.comments = null
  try {
    const response = await axios.get(`${API_URL}/posts/${postId}/comments`)
    comments[postId] = response.data
  } catch (err) {
    error.comments = 'Không thể tải bình luận. Vui lòng thử lại.'
    console.error('fetchComments error:', err)
  } finally {
    isLoadingComments.value = false
  }
}

// Toggle comments visibility
function toggleComments(postId) {
  if (selectedPostId.value === postId) {
    selectedPostId.value = null
  } else {
    fetchComments(postId)
  }
}

// Delete a post
async function deletePost(postId) {
  isDeleting.value = true
  deletingPostId.value = postId
  error.delete = null
  try {
    await axios.delete(`${API_URL}/posts/${postId}`)
    posts.value = posts.value.filter(p => p.id !== postId)
    if (selectedPostId.value === postId) {
      selectedPostId.value = null
    }
  } catch (err) {
    error.delete = 'Không thể xóa bài viết. Vui lòng thử lại.'
    console.error('deletePost error:', err)
  } finally {
    isDeleting.value = false
    deletingPostId.value = null
  }
}

// Add a new post
async function addPost() {
  if (!newPostTitle.value.trim() || !newPostBody.value.trim()) {
    error.add = 'Vui lòng nhập đầy đủ tiêu đề và nội dung.'
    return
  }

  isAdding.value = true
  error.add = null
  try {
    const response = await axios.post(`${API_URL}/posts`, {
      title: newPostTitle.value,
      body: newPostBody.value,
      userId: 1
    })
    posts.value.unshift(response.data)
    newPostTitle.value = ''
    newPostBody.value = ''
  } catch (err) {
    error.add = 'Không thể thêm bài viết. Vui lòng thử lại.'
    console.error('addPost error:', err)
  } finally {
    isAdding.value = false
  }
}

// Add a new comment
async function addComment(postId) {
  const name = (newCommentName[postId] || '').trim()
  const body = (newCommentBody[postId] || '').trim()
  if (!name || !body) {
    error.comments = 'Vui lòng nhập đầy đủ tên và nội dung bình luận.'
    return
  }

  isAddingComment.value = true
  addingCommentPostId.value = postId
  error.comments = null
  try {
    const response = await axios.post(`${API_URL}/comments`, {
      postId,
      name,
      body,
      email: 'user@example.com'
    })
    if (!comments[postId]) comments[postId] = []
    comments[postId].push(response.data)
    newCommentName[postId] = ''
    newCommentBody[postId] = ''
  } catch (err) {
    error.comments = 'Không thể thêm bình luận. Vui lòng thử lại.'
    console.error('addComment error:', err)
  } finally {
    isAddingComment.value = false
    addingCommentPostId.value = null
  }
}

// Delete a comment
async function deleteComment(postId, commentId) {
  deletingCommentId.value = commentId
  error.comments = null
  try {
    await axios.delete(`${API_URL}/comments/${commentId}`)
    comments[postId] = comments[postId].filter(c => c.id !== commentId)
  } catch (err) {
    error.comments = 'Không thể xóa bình luận. Vui lòng thử lại.'
    console.error('deleteComment error:', err)
  } finally {
    deletingCommentId.value = null
  }
}

// Start editing a comment
function startEditComment(comment) {
  editingCommentId.value = comment.id
  editCommentName.value = comment.name
  editCommentBody.value = comment.body
}

// Cancel editing
function cancelEditComment() {
  editingCommentId.value = null
  editCommentName.value = ''
  editCommentBody.value = ''
}

// Save edited comment
async function saveEditComment(postId, commentId) {
  if (!editCommentName.value.trim() || !editCommentBody.value.trim()) {
    error.comments = 'Vui lòng nhập đầy đủ tên và nội dung bình luận.'
    return
  }

  isSavingComment.value = true
  error.comments = null
  const updatedData = {
    name: editCommentName.value,
    body: editCommentBody.value,
    email: 'user@example.com',
    postId
  }
  try {
    const response = await axios.put(`${API_URL}/comments/${commentId}`, updatedData)
    const idx = comments[postId].findIndex(c => c.id === commentId)
    if (idx !== -1) {
      comments[postId][idx] = { ...comments[postId][idx], ...response.data }
    }
    cancelEditComment()
  } catch (err) {
    // JSONPlaceholder chỉ hỗ trợ PUT cho ID 1-500, comment mới (ID > 500) sẽ lỗi 500
    // Fallback: cập nhật local state
    const idx = comments[postId].findIndex(c => c.id === commentId)
    if (idx !== -1) {
      comments[postId][idx] = { ...comments[postId][idx], ...updatedData }
    }
    cancelEditComment()
  } finally {
    isSavingComment.value = false
  }
}

onMounted(() => {
  fetchPosts()
})
</script>

<template>
  <div class="app">
    <h1>Vue Lab 3 - CRUD Bài viết & Bình luận</h1>

    <!-- Add Post Form -->
    <section class="add-post-form">
      <h2>Thêm Bài Viết Mới</h2>
      <div class="form-group">
        <label for="postTitle">Tiêu đề:</label>
        <input
          id="postTitle"
          v-model="newPostTitle"
          type="text"
          placeholder="Nhập tiêu đề bài viết..."
        />
      </div>
      <div class="form-group">
        <label for="postBody">Nội dung:</label>
        <textarea
          id="postBody"
          v-model="newPostBody"
          placeholder="Nhập nội dung bài viết..."
          rows="4"
        ></textarea>
      </div>
      <button class="btn btn-add" @click="addPost" :disabled="isAdding">
        {{ isAdding ? 'Đang thêm...' : 'Thêm bài viết' }}
      </button>
      <p v-if="error.add" class="error">{{ error.add }}</p>
    </section>

    <!-- Posts List -->
    <section class="posts-section">
      <h2>Danh sách Bài viết</h2>

      <div v-if="isLoadingPosts" class="loading">Đang tải bài viết...</div>
      <p v-if="error.posts" class="error">{{ error.posts }}</p>
      <p v-if="error.delete" class="error">{{ error.delete }}</p>

      <div v-if="!isLoadingPosts && !error.posts" class="posts-list">
        <article v-for="post in posts" :key="post.id" class="post-card">
          <div class="post-header">
            <h3>{{ post.title }}</h3>
            <span class="post-id">#{{ post.id }}</span>
          </div>
          <p class="post-body">{{ post.body }}</p>

          <div class="post-actions">
            <button
              class="btn btn-danger"
              @click="deletePost(post.id)"
              :disabled="isDeleting && deletingPostId === post.id"
            >
              {{ isDeleting && deletingPostId === post.id ? 'Đang xóa...' : 'Xóa' }}
            </button>
            <button class="btn btn-info" @click="toggleComments(post.id)">
              {{ selectedPostId === post.id ? 'Ẩn Bình luận' : 'Xem Bình luận' }}
            </button>
          </div>

          <!-- Comments Section -->
          <div v-if="selectedPostId === post.id" class="comments-section">
            <div v-if="isLoadingComments" class="loading">Đang tải bình luận...</div>
            <p v-if="error.comments" class="error">{{ error.comments }}</p>

            <div v-if="!isLoadingComments && !error.comments && comments[post.id]">
              <h4>Bình luận ({{ comments[post.id].length }})</h4>
              <div
                v-for="comment in comments[post.id]"
                :key="comment.id"
                class="comment-card"
              >
                <!-- Edit mode -->
                <div v-if="editingCommentId === comment.id" class="comment-edit-form">
                  <input
                    v-model="editCommentName"
                    type="text"
                    placeholder="Tên..."
                  />
                  <textarea
                    v-model="editCommentBody"
                    placeholder="Nội dung..."
                    rows="2"
                  ></textarea>
                  <div class="comment-actions">
                    <button
                      class="btn btn-save"
                      @click="saveEditComment(post.id, comment.id)"
                      :disabled="isSavingComment"
                    >
                      {{ isSavingComment ? 'Đang lưu...' : 'Lưu' }}
                    </button>
                    <button class="btn btn-cancel" @click="cancelEditComment">Hủy</button>
                  </div>
                </div>
                <!-- Display mode -->
                <div v-else>
                  <p class="comment-name"><strong>{{ comment.name }}</strong></p>
                  <p class="comment-email">{{ comment.email }}</p>
                  <p class="comment-body">{{ comment.body }}</p>
                  <div class="comment-actions">
                    <button class="btn btn-edit" @click="startEditComment(comment)">Sửa</button>
                    <button
                      class="btn btn-danger btn-sm"
                      @click="deleteComment(post.id, comment.id)"
                      :disabled="deletingCommentId === comment.id"
                    >
                      {{ deletingCommentId === comment.id ? 'Đang xóa...' : 'Xóa' }}
                    </button>
                  </div>
                </div>
              </div>

              <!-- Add Comment Form -->
              <div class="add-comment-form">
                <h5>Thêm bình luận</h5>
                <input
                  v-model="newCommentName[post.id]"
                  type="text"
                  placeholder="Tên của bạn..."
                />
                <textarea
                  v-model="newCommentBody[post.id]"
                  placeholder="Nội dung bình luận..."
                  rows="2"
                ></textarea>
                <button
                  class="btn btn-add"
                  @click="addComment(post.id)"
                  :disabled="isAddingComment && addingCommentPostId === post.id"
                >
                  {{ isAddingComment && addingCommentPostId === post.id ? 'Đang thêm...' : 'Thêm bình luận' }}
                </button>
              </div>
            </div>
          </div>
        </article>
      </div>
    </section>
  </div>
</template>

<style scoped>
.app {
  max-width: 800px;
  margin: 0 auto;
  padding: 20px;
  font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
  color: #333;
}

h1 {
  text-align: center;
  color: #42b883;
  margin-bottom: 30px;
}

h2 {
  color: #2c3e50;
  border-bottom: 2px solid #42b883;
  padding-bottom: 8px;
  margin-bottom: 16px;
}

/* Form */
.add-post-form {
  background: #f8f9fa;
  padding: 20px;
  border-radius: 8px;
  margin-bottom: 30px;
  border: 1px solid #e0e0e0;
}

.form-group {
  margin-bottom: 12px;
}

.form-group label {
  display: block;
  font-weight: 600;
  margin-bottom: 4px;
  color: #2c3e50;
}

.form-group input,
.form-group textarea {
  width: 100%;
  padding: 10px 12px;
  border: 1px solid #ccc;
  border-radius: 6px;
  font-size: 14px;
  box-sizing: border-box;
  transition: border-color 0.2s;
}

.form-group input:focus,
.form-group textarea:focus {
  outline: none;
  border-color: #42b883;
  box-shadow: 0 0 0 2px rgba(66, 184, 131, 0.2);
}

/* Buttons */
.btn {
  padding: 8px 16px;
  border: none;
  border-radius: 6px;
  cursor: pointer;
  font-size: 14px;
  font-weight: 600;
  transition: background-color 0.2s, opacity 0.2s;
}

.btn:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.btn-add {
  background-color: #42b883;
  color: white;
  margin-top: 4px;
}

.btn-add:hover:not(:disabled) {
  background-color: #38a373;
}

.btn-danger {
  background-color: #e74c3c;
  color: white;
}

.btn-danger:hover:not(:disabled) {
  background-color: #c0392b;
}

.btn-info {
  background-color: #3498db;
  color: white;
}

.btn-info:hover:not(:disabled) {
  background-color: #2980b9;
}

/* Posts */
.posts-section {
  margin-top: 10px;
}

.posts-list {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.post-card {
  background: #fff;
  border: 1px solid #e0e0e0;
  border-radius: 8px;
  padding: 16px;
  transition: box-shadow 0.2s;
}

.post-card:hover {
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
}

.post-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  gap: 12px;
}

.post-header h3 {
  margin: 0;
  color: #2c3e50;
  text-transform: capitalize;
  flex: 1;
}

.post-id {
  color: #999;
  font-size: 13px;
  white-space: nowrap;
}

.post-body {
  color: #555;
  line-height: 1.6;
  margin: 8px 0 12px;
}

.post-actions {
  display: flex;
  gap: 8px;
}

/* Comments */
.comments-section {
  margin-top: 16px;
  padding-top: 16px;
  border-top: 1px dashed #ddd;
}

.comments-section h4 {
  color: #2c3e50;
  margin: 0 0 12px;
}

.comment-card {
  background: #f0f7f4;
  border-left: 3px solid #42b883;
  padding: 10px 14px;
  margin-bottom: 10px;
  border-radius: 0 6px 6px 0;
}

.comment-name {
  margin: 0 0 2px;
  color: #2c3e50;
}

.comment-email {
  margin: 0 0 6px;
  font-size: 12px;
  color: #888;
}

.comment-body {
  margin: 0 0 8px;
  color: #555;
  line-height: 1.5;
}

.comment-actions {
  display: flex;
  gap: 6px;
  margin-top: 6px;
}

.btn-edit {
  background-color: #f39c12;
  color: white;
  padding: 4px 12px;
  font-size: 12px;
}

.btn-edit:hover:not(:disabled) {
  background-color: #e08e0b;
}

.btn-sm {
  padding: 4px 12px;
  font-size: 12px;
}

.btn-save {
  background-color: #27ae60;
  color: white;
  padding: 4px 12px;
  font-size: 12px;
}

.btn-save:hover:not(:disabled) {
  background-color: #219a52;
}

.btn-cancel {
  background-color: #95a5a6;
  color: white;
  padding: 4px 12px;
  font-size: 12px;
}

.btn-cancel:hover:not(:disabled) {
  background-color: #7f8c8d;
}

/* Comment Edit Form */
.comment-edit-form input,
.comment-edit-form textarea {
  width: 100%;
  padding: 8px 10px;
  border: 1px solid #ccc;
  border-radius: 4px;
  font-size: 13px;
  box-sizing: border-box;
  margin-bottom: 6px;
}

.comment-edit-form input:focus,
.comment-edit-form textarea:focus {
  outline: none;
  border-color: #27ae60;
  box-shadow: 0 0 0 2px rgba(39, 174, 96, 0.2);
}

/* Add Comment Form */
.add-comment-form {
  margin-top: 14px;
  padding-top: 12px;
  border-top: 1px solid #dde;
}

.add-comment-form h5 {
  margin: 0 0 8px;
  color: #2c3e50;
  font-size: 14px;
}

.add-comment-form input,
.add-comment-form textarea {
  width: 100%;
  padding: 8px 10px;
  border: 1px solid #ccc;
  border-radius: 4px;
  font-size: 13px;
  box-sizing: border-box;
  margin-bottom: 6px;
}

.add-comment-form input:focus,
.add-comment-form textarea:focus {
  outline: none;
  border-color: #42b883;
  box-shadow: 0 0 0 2px rgba(66, 184, 131, 0.2);
}

/* Status */
.loading {
  text-align: center;
  padding: 20px;
  color: #3498db;
  font-weight: 600;
}

.error {
  color: #e74c3c;
  background: #ffeaea;
  padding: 10px 14px;
  border-radius: 6px;
  border: 1px solid #f5c6cb;
}
</style>
