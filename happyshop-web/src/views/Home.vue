<script setup>
import { ref, onMounted, watch } from 'vue'
import { useRouter } from 'vue-router'
import { productApi, categoryApi } from '../api'
import { useCartStore } from '../stores/cart'
import { useUserStore } from '../stores/user'
import { ElMessage } from 'element-plus'
import { useI18n } from 'vue-i18n'

const { t } = useI18n()
const router = useRouter()
const cartStore = useCartStore()
const userStore = useUserStore()

const products = ref([])
const categories = ref([])
const total = ref(0)
const loading = ref(false)
const query = ref({ page: 1, pageSize: 12, keyword: '', categoryId: null, sortBy: '' })

async function fetchProducts() {
  loading.value = true
  try {
    const params = { ...query.value }
    if (!params.categoryId) delete params.categoryId
    if (!params.keyword) delete params.keyword
    if (!params.sortBy) delete params.sortBy
    const res = await productApi.getList(params)
    products.value = res.data.items
    total.value = res.data.total
  } catch { } finally {
    loading.value = false
  }
}

async function fetchCategories() {
  try {
    const res = await categoryApi.getTree()
    categories.value = res.data
  } catch { }
}

async function addToCart(product) {
  if (!userStore.isLoggedIn) {
    router.push('/login')
    return
  }
  try {
    await cartStore.addItem(product.id)
    ElMessage.success(t('common.addedToCart'))
  } catch { }
}

function handleSearch() {
  query.value.page = 1
  fetchProducts()
}

function handleCategoryChange(id) {
  query.value.categoryId = id
  query.value.page = 1
  fetchProducts()
}

onMounted(() => {
  fetchProducts()
  fetchCategories()
})
</script>

<template>
  <div>
    <div style="display: flex; gap: 16px; margin-bottom: 20px; flex-wrap: wrap; align-items: center">
      <el-input v-model="query.keyword" :placeholder="t('home.searchPlaceholder')" style="width: 300px" clearable @clear="handleSearch" @keyup.enter="handleSearch">
        <template #append>
          <el-button :icon="'Search'" @click="handleSearch" />
        </template>
      </el-input>
      <el-select v-model="query.categoryId" :placeholder="t('home.allCategories')" clearable @change="handleCategoryChange" style="width: 180px">
        <el-option v-for="cat in categories" :key="cat.id" :label="cat.name" :value="cat.id" />
      </el-select>
      <el-select v-model="query.sortBy" :placeholder="t('home.sortBy')" clearable @change="fetchProducts" style="width: 150px">
        <el-option :label="t('home.latest')" value="" />
        <el-option :label="t('home.priceLowHigh')" value="price" />
        <el-option :label="t('home.bestSelling')" value="sales" />
      </el-select>
    </div>

    <el-row :gutter="16" v-loading="loading">
      <el-col :xs="24" :sm="12" :md="8" :lg="6" v-for="product in products" :key="product.id" style="margin-bottom: 16px">
        <el-card shadow="hover" style="cursor: pointer" @click="router.push(`/product/${product.id}`)">
          <div style="height: 200px; display: flex; align-items: center; justify-content: center; background: #f5f5f5; border-radius: 4px; overflow: hidden">
            <img v-if="product.imageUrl" :src="product.imageUrl" style="max-width: 100%; max-height: 100%; object-fit: cover" />
            <el-icon v-else :size="60" color="#ddd"><Goods /></el-icon>
          </div>
          <div style="padding: 12px 0 0">
            <h4 style="margin: 0 0 8px; overflow: hidden; text-overflow: ellipsis; white-space: nowrap">{{ product.name }}</h4>
            <div style="display: flex; justify-content: space-between; align-items: center">
              <span style="color: #f56c6c; font-size: 20px; font-weight: bold">${{ product.price }}</span>
              <el-button type="primary" size="small" :icon="'ShoppingCart'" @click.stop="addToCart(product)">{{ t('home.add') }}</el-button>
            </div>
            <div style="margin-top: 4px; color: #999; font-size: 12px">
              <span>{{ t('home.sales', { count: product.salesCount }) }}</span>
              <span style="margin-left: 12px">{{ t('home.stock', { count: product.stock }) }}</span>
            </div>
          </div>
        </el-card>
      </el-col>
    </el-row>

    <div v-if="!loading && products.length === 0" style="text-align: center; padding: 60px; color: #999">
      <el-empty :description="t('home.noProducts')" />
    </div>

    <div style="display: flex; justify-content: center; margin-top: 20px" v-if="total > query.pageSize">
      <el-pagination
        v-model:current-page="query.page"
        :page-size="query.pageSize"
        :total="total"
        layout="prev, pager, next"
        @current-change="fetchProducts"
      />
    </div>
  </div>
</template>
