<script setup>
defineProps({
  items: { type: Array, required: true },
  currentUser: { type: Object, default: null },
  electricians: { type: Array, default: () => [] },
  selectedAssignees: { type: Object, default: () => ({}) },
  busyTicketId: { type: Number, default: null }
})

const emit = defineEmits(['assign', 'change-status', 'select-assignee'])

const statusLabels = {
  New: 'Новая',
  InProgress: 'В работе',
  Closed: 'Закрыта',
  Cancelled: 'Отменена',
}
</script>

<template>
  <table>
    <thead>
      <tr>
        <th>ID</th>
        <th>Номер</th>
        <th>Тема</th>
        <th>Участок</th>
        <th>Описание</th>
        <th>Статус</th>
        <th>Исполнитель</th>
        <th>Действия</th>
      </tr>
    </thead>
    <tbody>
      <tr v-for="item in items" :key="item.id">
        <td>{{ item.id }}</td>
        <td>{{ item.number }}</td>
        <td>{{ item.title }}</td>
        <td>{{ item.siteName || item.siteId }}</td>
        <td>{{ item.description }}</td>
        <td>{{ statusLabels[item.status] || item.status }}</td>
        <td>
          <template v-if="currentUser?.role === 'Dispatcher' && item.status === 'New'">
            <select
              :value="selectedAssignees[item.id] || item.assigneeUserId || ''"
              :disabled="busyTicketId === item.id"
              @change="emit('select-assignee', item.id, Number($event.target.value))"
            >
              <option value="">Выберите электромонтёра</option>
              <option v-for="electrician in electricians" :key="electrician.id" :value="electrician.id">
                {{ electrician.name }}
              </option>
            </select>
            <button
              type="button"
              :disabled="!(selectedAssignees[item.id] || item.assigneeUserId) || busyTicketId === item.id"
              @click="emit('assign', item.id, selectedAssignees[item.id] || item.assigneeUserId)"
            >{{ item.assigneeUserId ? 'Переназначить' : 'Назначить' }}</button>
          </template>
          <template v-else>{{ item.assigneeFullName || 'Не назначен' }}</template>
        </td>
        <td>
          <template v-if="currentUser?.role === 'Dispatcher' && item.status === 'New'">
            <button type="button" :disabled="busyTicketId === item.id" @click="emit('change-status', item.id, 'Cancelled')">
              Отменить
            </button>
          </template>
          <template v-else-if="currentUser?.role === 'Electrician' && item.assigneeUserId === currentUser.id">
            <button
              v-if="item.status === 'New'"
              type="button"
              :disabled="busyTicketId === item.id"
              @click="emit('change-status', item.id, 'InProgress')"
            >В работу</button>
            <button
              v-if="item.status === 'InProgress'"
              type="button"
              :disabled="busyTicketId === item.id"
              @click="emit('change-status', item.id, 'Closed')"
            >Закрыть</button>
            <button
              v-if="item.status === 'New'"
              type="button"
              :disabled="busyTicketId === item.id"
              @click="emit('change-status', item.id, 'Cancelled')"
            >Отменить</button>
          </template>
          <span v-else>—</span>
        </td>
      </tr>
    </tbody>
  </table>
</template>

<style scoped>
table {
  width: 100%;
  border-collapse: collapse;
}

th, td {
  border: 1px solid #ccc;
  padding: 0.5rem;
  text-align: left;
}
</style>
