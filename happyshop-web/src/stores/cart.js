import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import { cartApi } from '../api'

export const useCartStore = defineStore('cart', () => {
  const items = ref([])

  const totalCount = computed(() => items.value.reduce((sum, item) => sum + item.quantity, 0))
  const totalPrice = computed(() => items.value.reduce((sum, item) => sum + item.price * item.quantity, 0))

  async function fetchCart() {
    const res = await cartApi.getCart()
    items.value = res.data
  }

  async function addItem(productId, quantity = 1) {
    await cartApi.add({ productId, quantity })
    await fetchCart()
  }

  async function updateItem(id, quantity) {
    await cartApi.update(id, { quantity })
    await fetchCart()
  }

  async function removeItem(id) {
    await cartApi.remove(id)
    await fetchCart()
  }

  async function clearCart() {
    await cartApi.clear()
    items.value = []
  }

  return { items, totalCount, totalPrice, fetchCart, addItem, updateItem, removeItem, clearCart }
})
