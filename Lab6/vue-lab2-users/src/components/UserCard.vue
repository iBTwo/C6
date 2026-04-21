<script setup>
defineProps({
  user: {
    type: Object,
    required: true
  }
})
</script>

<template>
  <div class="user-card">
    <img :src="user.avatar.replace('https://reqres.in', '')" :alt="user.first_name + ' ' + user.last_name" class="user-avatar" />
    <div class="user-info">
      <h3 class="user-name">{{ user.first_name }} {{ user.last_name }}</h3>
      <p class="user-email">{{ user.email }}</p>
      <span class="user-id">ID: {{ user.id }}</span>
    </div>
  </div>
</template>

<style scoped>
.user-card {
  background: #ffffff;
  border-radius: 12px;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.1);
  padding: 20px;
  text-align: center;
  transition: transform 0.2s ease, box-shadow 0.2s ease;
}

.user-card:hover {
  transform: translateY(-4px);
  box-shadow: 0 6px 20px rgba(0, 0, 0, 0.15);
}

.user-avatar {
  width: 100px;
  height: 100px;
  border-radius: 50%;
  object-fit: cover;
  border: 3px solid #42b883;
  margin-bottom: 12px;
}

.user-info {
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.user-name {
  margin: 0;
  font-size: 1.1rem;
  color: #2c3e50;
}

.user-email {
  margin: 0;
  font-size: 0.85rem;
  color: #666;
  word-break: break-all;
}

.user-id {
  font-size: 0.75rem;
  color: #999;
  margin-top: 4px;
}
</style>
