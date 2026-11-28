<script setup>
import { onMounted, ref } from 'vue'
import { getSummary } from '../api/tickets'

const rows = ref([])
const error = ref('')
const loading = ref(true)
const statusLabels = {
  New: 'Новая',
  InProgress: 'В работе',
  Closed: 'Закрыта',
  Cancelled: 'Отменена',
}

onMounted(async () => {
  try {
    rows.value = await getSummary()
  } catch {
    error.value = 'Не удалось загрузить сводку'
  } finally {
    loading.value = false
  }
})
</script>

<template>
  <section>
    <h2>Сводка заявок по статусам</h2>
    <p v-if="loading">Загрузка...</p>
    <p v-else-if="error" class="error" role="alert">{{ error }}</p>
    <table v-else>
      <thead><tr><th>Статус</th><th>Количество</th></tr></thead>
      <tbody>
        <tr v-for="row in rows" :key="row.status">
          <td>{{ statusLabels[row.status] || row.status }}</td>
          <td>{{ row.count }}</td>
        </tr>
      </tbody>
    </table>
  </section>
</template>

<style scoped>
table { width: 100%; border-collapse: collapse; }
th, td { border: 1px solid #ccc; padding: 0.5rem; text-align: left; }
.error { color: #a00; }
</style>
