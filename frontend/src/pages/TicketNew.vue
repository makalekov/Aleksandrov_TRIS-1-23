<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { createTicket, getNetworkSites } from '../api/tickets'
import { ApiError } from '../api/client'

const router = useRouter()

const form = ref({
  title: '',
  siteId: null,
  description: ''
})

const error = ref('')
const isSubmitting = ref(false)
const sites = ref([])
const isLoadingSites = ref(true)

onMounted(async () => {
  try {
    sites.value = await getNetworkSites()
  } catch {
    error.value = 'Не удалось загрузить справочник участков'
  } finally {
    isLoadingSites.value = false
  }
})

async function onCreate() {
  if (isSubmitting.value) return // Защита от двойного клика
  isSubmitting.value = true
  error.value = ''

  const title = form.value.title.trim()
  const siteId = form.value.siteId
  const description = form.value.description.trim()

  // Локальная валидация перед отправкой
  if (title.length < 5 || title.length > 80) {
    error.value = 'Тема: от 5 до 80 символов'
    isSubmitting.value = false
    return
  }
  if (!siteId || siteId <= 0) {
    error.value = 'Укажите корректный номер участка (больше нуля)'
    isSubmitting.value = false
    return
  }
  if (description.length < 10 || description.length > 500) {
    error.value = 'Описание: от 10 до 500 символов'
    isSubmitting.value = false
    return
  }

  try {
    await createTicket({
      title,
      siteId: Number(siteId),
      description
    })
    
    router.push('/')
  } catch (err) {
    if (err instanceof ApiError && err.status === 400) {
      error.value = err.details?.detail || err.details?.title || err.message || 'Проверьте поля'
    } else if (err instanceof ApiError && err.status === 401) {
      error.value = 'Сессия завершилась. Войдите в систему снова.'
    } else if (err instanceof ApiError && err.status === 403) {
      error.value = 'У вашей роли нет права создавать заявки'
    } else if (err instanceof ApiError && err.status >= 500) {
      error.value = 'Сервер не смог обработать запрос'
    } else {
      error.value = 'Нет связи с сервером'
    }
  } finally {
    isSubmitting.value = false
  }
}
</script>

<template>
  <section>
    <h2>Новая заявка</h2>
    
    <form @submit.prevent="onCreate">
      <div class="field">
        <label for="title">Тема (5–80 символов)</label>
        <input id="title" v-model="form.title" type="text" autofocus :disabled="isSubmitting" />
      </div>

      <div class="field">
        <label for="siteId">Участок сети</label>
        <select id="siteId" v-model.number="form.siteId" :disabled="isSubmitting || isLoadingSites">
          <option :value="null">{{ isLoadingSites ? 'Загружаем участки…' : 'Выберите участок' }}</option>
          <option v-for="site in sites" :key="site.id" :value="site.id">{{ site.name }}</option>
        </select>
      </div>

      <div class="field">
        <label for="description">Описание (10–500 символов)</label>
        <textarea id="description" v-model="form.description" :disabled="isSubmitting"></textarea>
      </div>

      <p v-if="error" class="error">{{ error }}</p>

      <button type="submit" :disabled="isSubmitting">
        {{ isSubmitting ? 'Создаем...' : 'Создать' }}
      </button>
    </form>
  </section>
</template>

<style scoped>
form { display: flex; flex-direction: column; gap: 1rem; max-width: 400px; }
.field { display: flex; flex-direction: column; gap: 0.25rem; }
label { font-weight: 600; }
input, textarea, select { padding: 0.5rem; border: 1px solid #ccc; border-radius: 4px; }
button { padding: 0.5rem; cursor: pointer; }
button:disabled { background: #eee; cursor: not-allowed; }
.error { color: red; font-size: 0.9rem; margin: 0; }
</style>
