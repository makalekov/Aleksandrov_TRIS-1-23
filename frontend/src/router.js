import { createRouter, createWebHistory } from 'vue-router'
import TicketList from './pages/TicketList.vue'
import TicketNew from './pages/TicketNew.vue'
import Login from './pages/Login.vue'
import Summary from './pages/Summary.vue'
import { currentUser, refreshCurrentUser } from './api/auth'
import { USE_MOCK } from './api/client'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', component: TicketList, meta: { requiresAuth: true } },
    { path: '/new', component: TicketNew, meta: { roles: ['Dispatcher'] } },
    { path: '/summary', component: Summary, meta: { roles: ['Manager'] } },
    { path: '/login', component: Login }
  ]
})

router.beforeEach(async (to) => {
  if (USE_MOCK || to.path === '/login') return true
  const user = await refreshCurrentUser()
  if (!user && (to.meta.requiresAuth || to.meta.roles))
    return { path: '/login', query: { redirect: to.fullPath } }
  if (to.meta.roles && !to.meta.roles.includes(currentUser.value?.role)) return '/'
  if (to.path === '/login' && user) return '/'
  return true
})

export default router
