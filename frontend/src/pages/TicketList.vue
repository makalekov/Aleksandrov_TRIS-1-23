<script setup>
import { ref, reactive, onMounted } from 'vue'
import { assignTicket, changeTicketStatus, getElectricians, getTickets } from '../api/tickets'
import TicketTable from '../components/TicketTable.vue'
import { ApiError } from '../api/client'
import { currentUser } from '../api/auth'

//loading, empty, data, error
const screen = ref('loading')
const items = ref([])
const errorMessage = ref('')
const actionError = ref('')
const electricians = ref([])
const selectedAssignees = reactive({})
const busyTicketId = ref(null)

async function loadTickets() {
  screen.value = 'loading'
  try {
    const data = await getTickets()
    items.value = data
    if (currentUser.value?.role === 'Dispatcher') {
      electricians.value = await getElectricians()
    }
    if (data.length === 0) {
      screen.value = 'empty'
    } else {
      screen.value = 'data'
    }
  } catch (error) {
    screen.value = 'error'
    if (error instanceof ApiError && error.status >= 500) {
      errorMessage.value = 'Сервер не смог обработать запрос'
    } else if (error instanceof ApiError && error.status === 401) {
      errorMessage.value = 'Войдите в систему, чтобы посмотреть заявки'
    } else if (error instanceof ApiError) {
      errorMessage.value = error.message
    } else {
      errorMessage.value = 'Нет связи с сервером'
    }
  }
}

async function assign(ticketId, assigneeUserId) {
  assigneeUserId = Number(assigneeUserId)
  if (!assigneeUserId) return
  await performAction(ticketId, () => assignTicket(ticketId, assigneeUserId))
}

function selectAssignee(ticketId, assigneeUserId) {
  selectedAssignees[ticketId] = assigneeUserId
}

async function setStatus(ticketId, status) {
  await performAction(ticketId, () => changeTicketStatus(ticketId, status))
}

async function performAction(ticketId, action) {
  actionError.value = ''
  busyTicketId.value = ticketId
  try {
    await action()
    await loadTickets()
  } catch (error) {
    actionError.value = error instanceof ApiError
      ? error.message
      : 'Не удалось выполнить действие. Проверьте соединение с сервером.'
  } finally {
    busyTicketId.value = null
  }
}

onMounted(() => {
  loadTickets()
})
</script>

<template>
  <section>
    <h2>Заявки на повреждение кабеля</h2>

    <p v-if="actionError" class="status-msg error" role="alert">{{ actionError }}</p>

    <div v-if="screen === 'loading'" class="status-msg">Загрузка...</div>

    <div v-else-if="screen === 'error'" class="status-msg error">{{ errorMessage }}</div>

    <div v-else-if="screen === 'empty'" class="status-msg">Записей пока нет</div>

    <div v-else-if="screen === 'data'">
      <TicketTable
        :items="items"
        :current-user="currentUser"
        :electricians="electricians"
        :selected-assignees="selectedAssignees"
        :busy-ticket-id="busyTicketId"
        @assign="assign"
        @select-assignee="selectAssignee"
        @change-status="setStatus"
      />
    </div>
  </section>
</template>

<style scoped>
.status-msg {
  padding: 1rem;
  text-align: center;
  border: 1px dashed #ccc;
  border-radius: 4px;
}
.error {
  color: red;
  border-color: red;
}
</style>
