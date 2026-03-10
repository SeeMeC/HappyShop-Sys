<script setup>
import { ref, onMounted } from 'vue'
import { orderApi } from '../../api'
import { useI18n } from 'vue-i18n'

const { t } = useI18n()
const stats = ref({ totalOrders: 0, totalRevenue: 0, pendingOrders: 0, todayOrders: 0 })

onMounted(async () => {
  try {
    const res = await orderApi.getStats()
    stats.value = res.data
  } catch { }
})
</script>

<template>
  <div>
    <h2 style="margin: 0 0 20px">{{ t('admin.dashboard.title') }}</h2>
    <el-row :gutter="20">
      <el-col :span="6">
        <el-card shadow="hover">
          <el-statistic :title="t('admin.dashboard.totalOrders')" :value="stats.totalOrders">
            <template #prefix><el-icon><List /></el-icon></template>
          </el-statistic>
        </el-card>
      </el-col>
      <el-col :span="6">
        <el-card shadow="hover">
          <el-statistic :title="t('admin.dashboard.totalRevenue')" :value="stats.totalRevenue" :precision="2" prefix="$" />
        </el-card>
      </el-col>
      <el-col :span="6">
        <el-card shadow="hover">
          <el-statistic :title="t('admin.dashboard.pendingOrders')" :value="stats.pendingOrders">
            <template #prefix><el-icon style="color:#e6a23c"><Warning /></el-icon></template>
          </el-statistic>
        </el-card>
      </el-col>
      <el-col :span="6">
        <el-card shadow="hover">
          <el-statistic :title="t('admin.dashboard.todayOrders')" :value="stats.todayOrders">
            <template #prefix><el-icon style="color:#67c23a"><TrendCharts /></el-icon></template>
          </el-statistic>
        </el-card>
      </el-col>
    </el-row>
  </div>
</template>
