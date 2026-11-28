import { ref } from 'vue'
import { apiRequest } from './client'

export const currentUser = ref(null)

export async function refreshCurrentUser() {
  try {
    currentUser.value = await apiRequest('/api/auth/me')
  } catch {
    currentUser.value = null
  }
  return currentUser.value
}

export async function login(credentials) {
  currentUser.value = await apiRequest('/api/auth/login', {
    method: 'POST',
    body: JSON.stringify(credentials),
  })
  return currentUser.value
}

export async function logout() {
  await apiRequest('/api/auth/logout', { method: 'POST' })
  currentUser.value = null
}
