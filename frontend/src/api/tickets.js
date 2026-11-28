import { mockCreateTicket, mockGetTickets } from './mockTickets'
import { apiRequest, ApiError, USE_MOCK } from './client'

async function mockRequest(response) {
  if (!response.ok) {
    throw new ApiError(response.status, response.data?.error || `HTTP ${response.status}`, response.data)
  }
  return response.data
}

export async function getTickets() {
  if (USE_MOCK) return mockRequest(await mockGetTickets())
  return apiRequest('/api/cable-tickets')
}

export async function createTicket(body) {
  if (USE_MOCK) return mockRequest(await mockCreateTicket(body))
  return apiRequest('/api/cable-tickets', {
    method: 'POST',
    body: JSON.stringify(body),
  })
}

export async function getSummary() {
  return apiRequest('/api/cable-tickets/summary')
}

export async function assignTicket(id, assigneeUserId) {
  return apiRequest(`/api/cable-tickets/${id}/assignee`, {
    method: 'PATCH',
    body: JSON.stringify({ assigneeUserId }),
  })
}

export async function changeTicketStatus(id, status) {
  return apiRequest(`/api/cable-tickets/${id}/status`, {
    method: 'PATCH',
    body: JSON.stringify({ status }),
  })
}

export async function getNetworkSites() {
  return apiRequest('/api/network-sites')
}

export async function getElectricians() {
  return apiRequest('/api/users/electricians')
}
