<script setup>
import { ref, onMounted, computed } from 'vue'
import { orderApi } from '../../api'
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
    const res = await orderApi.getAllOrders(params)
    orders.value = res.data.items
    total.value = res.data.total
  } catch { } finally {
    loading.value = false
  }
}

async function handleShip(order) {
  await ElMessageBox.confirm(t('admin.orders.shipConfirm'), t('admin.orders.shipTitle'))
  try {
    await orderApi.ship(order.id)
    ElMessage.success(t('admin.orders.shipped'))
    fetchOrders()
  } catch { }
}

async function handleComplete(order) {
  await ElMessageBox.confirm(t('admin.orders.completeConfirm'), t('admin.orders.completeTitle'))
  try {
    await orderApi.complete(order.id)
    ElMessage.success(t('admin.orders.orderCompleted'))
    fetchOrders()
  } catch { }
}

onMounted(fetchOrders)
</script>

<template>
  <div>
    <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px">
      <h2 style="margin: 0">{{ t('admin.orders.title') }}</h2>
      <el-select v-model="query.status" :placeholder="t('order.allStatus')" clearable @change="fetchOrders" style="width: 160px">
        <el-option :label="t('order.all')" value="" />
        <el-option v-for="(val, key) in statusMap" :key="key" :label="val.text" :value="key" />
      </el-select>
    </div>

    <el-card>
      <el-table :data="orders" v-loading="loading">
        <el-table-column prop="orderNo" :label="t('admin.orders.orderNo')" width="200" />
        <el-table-column :label="t('order.items')" min-width="200">
          <template #default="{ row }">
            <div v-for="item in row.items" :key="item.id" style="font-size: 12px">
              {{ item.productName }} x{{ item.quantity }}
            </div>
          </template>
        </el-table-column>
        <el-table-column :label="t('order.total')" width="100">
          <template #default="{ row }">${{ row.totalAmount }}</template>
        </el-table-column>
        <el-table-column :label="t('common.status')" width="110">
          <template #default="{ row }">
            <el-tag :type="statusMap[row.status]?.type" size="small">{{ statusMap[row.status]?.text }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column :label="t('cart.address')" width="160">
          <template #default="{ row }">
            <div style="font-size: 12px">{{ row.shippingName }}</div>
            <div style="font-size: 12px; color: #999">{{ row.shippingPhone }}</div>
          </template>
        </el-table-column>
        <el-table-column :label="t('order.created')" width="160">
          <template #default="{ row }">{{ new Date(row.createdAt).toLocaleString() }}</template>
        </el-table-column>
        <el-table-column :label="t('common.actions')" width="140" fixed="right">
          <template #default="{ row }">
            <el-button v-if="row.status === 'paid'" text type="primary" size="small" @click="handleShip(row)">{{ t('admin.orders.ship') }}</el-button>
            <el-button v-if="row.status === 'shipping'" text type="success" size="small" @click="handleComplete(row)">{{ t('admin.orders.complete') }}</el-button>
          </template>
        </el-table-column>
      </el-table>
      <div style="display: flex; justify-content: center; margin-top: 16px" v-if="total > query.pageSize">
        <el-pagination v-model:current-page="query.page" :page-size="query.pageSize" :total="total" layout="prev, pager, next" @current-change="fetchOrders" />
      </div>
    </el-card>
  </div>
</template>
