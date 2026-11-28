<script setup>
import { ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ApiError } from '../api/client'
import { login } from '../api/auth'

const route = useRoute()
const router = useRouter()
const credentials = ref({ login: '', password: '' })
const error = ref('')
const submitting = ref(false)

async function handleLogin() {
  if (submitting.value) return
  error.value = ''
  submitting.value = true
  try {
    await login(credentials.value)
    const destination = typeof route.query.redirect === 'string' ? route.query.redirect : '/'
    await router.replace(destination)
  } catch (err) {
    error.value = err instanceof ApiError && err.status === 401
      ? 'Неверный логин или пароль'
      : 'Не удалось связаться с сервером'
  } finally {
    submitting.value = false
  }
}
</script>

<template>
  <section>
    <h2>Вход в систему</h2>
    <form @submit.prevent="handleLogin">
      <label for="login">Логин</label>
      <input id="login" v-model.trim="credentials.login" type="text" autocomplete="username" required />

      <label for="password">Пароль</label>
      <input id="password" v-model="credentials.password" type="password" autocomplete="current-password" required />

      <p v-if="error" class="error" role="alert">{{ error }}</p>
      <button type="submit" :disabled="submitting">{{ submitting ? 'Входим...' : 'Войти' }}</button>
    </form>
    <p class="hint">Учебные учётные данные приведены в README.</p>
  </section>
</template>

<style scoped>
form { display: flex; flex-direction: column; gap: 0.75rem; max-width: 400px; }
label { font-weight: 600; }
.error { color: #a00; margin: 0; }
.hint { color: #555; font-size: 0.9rem; }
</style>
