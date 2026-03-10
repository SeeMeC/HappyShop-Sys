<script setup>
import { ref, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { productApi } from '../api'
import { useCartStore } from '../stores/cart'
import { useUserStore } from '../stores/user'
import { ElMessage } from 'element-plus'
import { useI18n } from 'vue-i18n'

const { t } = useI18n()
const route = useRoute()
const router = useRouter()
const cartStore = useCartStore()
const userStore = useUserStore()

const product = ref(null)
const quantity = ref(1)
const loading = ref(true)

onMounted(async () => {
  try {
    const res = await productApi.getById(route.params.id)
    product.value = res.data
  } catch {
    ElMessage.error(t('product.notFound'))
    router.push('/')
  } finally {
    loading.value = false
  }
})

async function addToCart() {
  if (!userStore.isLoggedIn) {
    router.push('/login')
    return
  }
  try {
    await cartStore.addItem(product.value.id, quantity.value)
    ElMessage.success(t('common.addedToCart'))
  } catch { }
}
</script>

<template>
  <div style="max-width: 900px; margin: 0 auto" v-loading="loading">
    <el-button text :icon="'ArrowLeft'" @click="router.back()" style="margin-bottom: 16px">{{ t('common.back') }}</el-button>
    <el-card v-if="product">
      <el-row :gutter="32">
        <el-col :span="12">
          <div style="height: 400px; display: flex; align-items: center; justify-content: center; background: #f5f5f5; border-radius: 8px">
            <img v-if="product.imageUrl" :src="product.imageUrl" style="max-width: 100%; max-height: 100%; object-fit: contain" />
            <el-icon v-else :size="100" color="#ddd"><Goods /></el-icon>
          </div>
        </el-col>
        <el-col :span="12">
          <h1 style="margin: 0 0 16px">{{ product.name }}</h1>
          <el-tag v-if="product.categoryName" style="margin-bottom: 12px">{{ product.categoryName }}</el-tag>
          <div style="margin-bottom: 16px">
            <span style="color: #f56c6c; font-size: 32px; font-weight: bold">${{ product.price }}</span>
          </div>
          <div style="color: #666; margin-bottom: 12px">
            <p>{{ t('product.stock', { count: product.stock }) }}</p>
            <p>{{ t('product.sales', { count: product.salesCount }) }}</p>
          </div>
          <div v-if="product.tags?.length" style="margin-bottom: 16px">
            <el-tag v-for="tag in product.tags" :key="tag" type="info" style="margin-right: 8px">{{ tag }}</el-tag>
          </div>
          <div style="display: flex; align-items: center; gap: 16px; margin-top: 24px">
            <el-input-number v-model="quantity" :min="1" :max="product.stock" />
            <el-button type="primary" size="large" :icon="'ShoppingCart'" :disabled="product.stock === 0" @click="addToCart">
              {{ product.stock === 0 ? t('product.outOfStock') : t('product.addToCart') }}
            </el-button>
          </div>
        </el-col>
      </el-row>
      <div v-if="product.description" style="margin-top: 32px; border-top: 1px solid #eee; padding-top: 24px">
        <h3>{{ t('product.description') }}</h3>
        <p style="color: #666; line-height: 1.8; white-space: pre-wrap">{{ product.description }}</p>
      </div>
    </el-card>
  </div>
</template>
