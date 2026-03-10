import axios from 'axios'
import { ElMessage } from 'element-plus'
import router from '../router'
import i18n from '../i18n'

const { t } = i18n.global

const api = axios.create({
  baseURL: '/api',
  timeout: 10000
})

api.interceptors.request.use(config => {
  const token = localStorage.getItem('token')
  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }
  const locale = localStorage.getItem('locale') || 'zh-TW'
  config.headers['Accept-Language'] = locale
  return config
})

api.interceptors.response.use(
  response => {
    const res = response.data
    if (res.code !== 200) {
      ElMessage.error(res.message || t('common.requestFailed'))
      if (res.code === 401) {
        localStorage.removeItem('token')
        router.push('/login')
      }
      return Promise.reject(new Error(res.message))
    }
    return res
  },
  error => {
    if (error.response?.status === 401) {
      localStorage.removeItem('token')
      router.push('/login')
      ElMessage.error(t('common.unauthorized'))
      return Promise.reject(error)
    }
    if (error.response?.status === 403) {
      ElMessage.error(t('common.forbidden'))
      return Promise.reject(error)
    }
    const data = error.response?.data
    let msg = t('common.networkError')
    if (data?.errors) {
      msg = Object.values(data.errors).flat().join('; ')
    } else if (data?.message) {
      msg = data.message
    } else if (error.code === 'ECONNABORTED') {
      msg = t('common.requestTimeout')
    } else if (error.response?.status >= 500) {
      msg = t('common.serverError')
    }
    ElMessage.error(msg)
    return Promise.reject(error)
  }
)

// Auth
export const authApi = {
  login: (data) => api.post('/auth/login', data),
  register: (data) => api.post('/auth/register', data),
  changePassword: (data) => api.post('/auth/change-password', data)
}

// User
export const userApi = {
  getProfile: () => api.get('/user/profile'),
  updateProfile: (data) => api.put('/user/profile', data)
}

// Category
export const categoryApi = {
  getTree: () => api.get('/category'),
  getById: (id) => api.get(`/category/${id}`),
  create: (data) => api.post('/category', data),
  update: (id, data) => api.put(`/category/${id}`, data),
  delete: (id) => api.delete(`/category/${id}`)
}

// Product
export const productApi = {
  getList: (params) => api.get('/product', { params }),
  getById: (id) => api.get(`/product/${id}`),
  create: (data) => api.post('/product', data),
  update: (id, data) => api.put(`/product/${id}`, data),
  delete: (id) => api.delete(`/product/${id}`)
}

// Cart
export const cartApi = {
  getCart: () => api.get('/cart'),
  add: (data) => api.post('/cart', data),
  update: (id, data) => api.put(`/cart/${id}`, data),
  remove: (id) => api.delete(`/cart/${id}`),
  clear: () => api.delete('/cart')
}

// Order
export const orderApi = {
  getList: (params) => api.get('/order', { params }),
  getById: (id) => api.get(`/order/${id}`),
  create: (data) => api.post('/order', data),
  pay: (id) => api.put(`/order/${id}/pay`),
  cancel: (id) => api.put(`/order/${id}/cancel`),
  // Admin
  getAllOrders: (params) => api.get('/order/all', { params }),
  ship: (id) => api.put(`/order/${id}/ship`),
  complete: (id) => api.put(`/order/${id}/complete`),
  getStats: () => api.get('/order/stats')
}

export default api
