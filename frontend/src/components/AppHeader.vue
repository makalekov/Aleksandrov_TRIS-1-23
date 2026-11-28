<script setup>
import { useRouter } from 'vue-router'
import { currentUser, logout } from '../api/auth'

const router = useRouter()

async function onLogout() {
  await logout()
  await router.replace('/login')
}
</script>

<template>
  <header class="app-header">
    <h1>Учёт повреждений кабеля · ТТК</h1>
    <nav>
      <template v-if="currentUser">
        <router-link to="/">Список</router-link>
        <router-link v-if="currentUser.role === 'Dispatcher'" to="/new">Создать</router-link>
        <router-link v-if="currentUser.role === 'Manager'" to="/summary">Сводка</router-link>
        <span class="identity">{{ currentUser.login }} · {{ currentUser.role }}</span>
        <button type="button" @click="onLogout">Выйти</button>
      </template>
      <router-link v-else to="/login">Вход</router-link>
    </nav>
  </header>
</template>

<style scoped>
.app-header { border-bottom: 1px solid #ccc; padding: 1rem 2rem; margin-bottom: 1rem; }
.app-header h1 { margin: 0 0 0.5rem; font-size: 1.25rem; }
.app-header nav { display: flex; align-items: center; gap: 1rem; flex-wrap: wrap; }
.app-header a { text-decoration: none; color: #0066cc; }
.app-header a.router-link-active { font-weight: bold; color: #000; }
.identity { margin-left: auto; color: #555; }
</style>
