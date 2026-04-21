<template>
  <div>
    <h1>Quản lý Blog</h1>
    <div class="container">
      <PostList :selectedId="selectedPostId" @select="selectedPostId = $event" />
      <PostDetail :postId="selectedPostId" />
    </div>
  </div>
</template>

<script>
import PostList from './components/PostList.vue'
import PostDetail from './components/PostDetail.vue'

export default {
  components: { PostList, PostDetail },
  data() {
    return {
      selectedPostId: null
    }
  }
}
</script>
