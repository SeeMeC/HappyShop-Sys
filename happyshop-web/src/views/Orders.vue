<script setup>
import { ref, onMounted, computed } from 'vue'
import { orderApi } from '../api'
import { ElMessage, ElMessageBox } from 'element-plus'
import { useI18n } from 'vue-i18n'

const { t } = useI18n()
const orders = ref([])
const total = ref(0)
const loading = ref(false)
const query = ref({ page: 1, pageSize: 10, status: '' })

const statusMap = computed(() => ({
  pending: { text: t('order.pending'), type: 'warning' },
  paid: { text: t('order.paid'), type: 'success' },
  shipping: { text: t('order.shipping'), type: 'primary' },
  completed: { text: t('order.completed'), type: 'info' },
  cancelled: { text: t('order.cancelled'), type: 'danger' }
}))

async function fetchOrders() {
  loading.value = true
  try {
    const params = { ...query.value }
    if (!params.status) delete params.status
    const res = await orderApi.getList(params)
    orders.value = res.data.items
    total.value = res.data.total
  } catch { } finally {
    loading.value = false
  }
}

async function handlePay(order) {
  await ElMessageBox.confirm(t('order.confirmPay'), t('order.payTitle'))
  try {
    await orderApi.pay(order.id)
    ElMessage.success(t('order.paySuccess'))
    fetchOrders()
  } catch { }
}

async function handleCancel(order) {
  await ElMessageBox.confirm(t('order.confirmCancel'), t('order.cancelTitle'))
  try {
    await orderApi.cancel(order.id)
    ElMessage.success(t('order.orderCancelled'))
    fetchOrders()
  } catch { }
}

onMounted(fetchOrders)
</script>

<template>
  <div style="max-width: 900px; margin: 0 auto">
    <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 20px">
      <h2 style="margin: 0">{{ t('order.title') }}</h2>
      <el-select v-model="query.status" :placeholder="t('order.allStatus')" clearable @change="fetchOrders" style="width: 160px">
        <el-option :label="t('order.all')" value="" />
        <el-option v-for="(val, key) in statusMap" :key="key" :label="val.text" :value="key" />
      </el-select>
    </div>

    <div v-loading="loading">
      <el-card v-for="order in orders" :key="order.id" style="margin-bottom: 16px">
        <div style="display: flex; justify-content: space-between; margin-bottom: 12px">
          <div>
            <span style="color: #999">{{ t('order.orderNo', { orderNo: '' }) }}</span><b>{{ order.orderNo }}</b>
            <el-tag :type="statusMap[order.status]?.type" size="small" style="margin-left: 12px">{{ statusMap[order.status]?.text }}</el-tag>
          </div>
          <span style="color: #999">{{ new Date(order.createdAt).toLocaleString() }}</span>
        </div>
        <div v-for="item in order.items" :key="item.id" style="display: flex; align-items: center; gap: 12px; padding: 8px 0; border-top: 1px solid #f0f0f0">
          <img v-if="item.productImage" :src="item.productImage" style="width: 50px; height: 50px; object-fit: cover; border-radius: 4px" />
          <div style="flex: 1">{{ item.productName }}</div>
          <div style="color: #999">x{{ item.quantity }}</div>
          <div style="width: 100px; text-align: right">${{ item.subtotal }}</div>
        </div>
        <div style="display: flex; justify-content: flex-end; align-items: center; gap: 12px; margin-top: 12px; padding-top: 12px; border-top: 1px solid #eee">
          <span>{{ t('order.total') }}: <b style="color: #f56c6c; font-size: 18px">${{ order.totalAmount }}</b></span>
          <el-button v-if="order.status === 'pending'" type="primary" size="small" @click="handlePay(order)">{{ t('order.payNow') }}</el-button>
          <el-button v-if="order.status === 'pending'" type="danger" size="small" text @click="handleCancel(order)">{{ t('order.cancelOrder') }}</el-button>
        </div>
      </el-card>
    </div>

    <el-empty v-if="!loading && orders.length === 0" :description="t('order.noOrders')" />

    <div style="display: flex; justify-content: center; margin-top: 20px" v-if="total > query.pageSize">
      <el-pagination v-model:current-page="query.page" :page-size="query.pageSize" :total="total" layout="prev, pager, next" @current-change="fetchOrders" />
    </div>
  </div>
</template>
