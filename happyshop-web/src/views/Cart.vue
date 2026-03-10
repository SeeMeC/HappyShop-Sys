<script setup>
import { onMounted, computed } from 'vue'
import { useRouter } from 'vue-router'
import { useCartStore } from '../stores/cart'
import { orderApi } from '../api'
import { ElMessage, ElMessageBox } from 'element-plus'
import { ref } from 'vue'
import { useI18n } from 'vue-i18n'

const { t } = useI18n()
const router = useRouter()
const cartStore = useCartStore()
const showCheckout = ref(false)
const checkoutLoading = ref(false)
const orderForm = ref({ shippingName: '', shippingPhone: '', shippingAddress: '', remark: '' })

onMounted(() => cartStore.fetchCart())

async function handleQuantityChange(item, val) {
  await cartStore.updateItem(item.id, val)
}

async function handleRemove(item) {
  await ElMessageBox.confirm(t('cart.removeConfirm'), t('common.confirm'))
  await cartStore.removeItem(item.id)
  ElMessage.success(t('cart.removed'))
}

async function handleClear() {
  await ElMessageBox.confirm(t('cart.clearConfirm'), t('common.confirm'))
  await cartStore.clearCart()
}

async function submitOrder() {
  if (!orderForm.value.shippingName || !orderForm.value.shippingPhone || !orderForm.value.shippingAddress) {
    ElMessage.warning(t('cart.fillShipping'))
    return
  }
  checkoutLoading.value = true
  try {
    const data = {
      ...orderForm.value,
      items: cartStore.items.map(item => ({ productId: item.productId, quantity: item.quantity }))
    }
    await orderApi.create(data)
    ElMessage.success(t('cart.orderSuccess'))
    showCheckout.value = false
    cartStore.items = []
    router.push('/orders')
  } catch { } finally {
    checkoutLoading.value = false
  }
}
</script>

<template>
  <div style="max-width: 900px; margin: 0 auto">
    <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 20px">
      <h2 style="margin: 0">{{ t('cart.title') }}</h2>
      <el-button v-if="cartStore.items.length" text type="danger" @click="handleClear">{{ t('cart.clear') }}</el-button>
    </div>

    <el-card v-if="cartStore.items.length">
      <el-table :data="cartStore.items" style="width: 100%">
        <el-table-column :label="t('cart.product')" min-width="200">
          <template #default="{ row }">
            <div style="display: flex; align-items: center; gap: 12px">
              <img v-if="row.productImage" :src="row.productImage" style="width: 60px; height: 60px; object-fit: cover; border-radius: 4px" />
              <span>{{ row.productName }}</span>
            </div>
          </template>
        </el-table-column>
        <el-table-column :label="t('cart.price')" width="120">
          <template #default="{ row }">${{ row.price }}</template>
        </el-table-column>
        <el-table-column :label="t('cart.quantity')" width="160">
          <template #default="{ row }">
            <el-input-number v-model="row.quantity" :min="1" :max="row.stock" size="small" @change="(val) => handleQuantityChange(row, val)" />
          </template>
        </el-table-column>
        <el-table-column :label="t('cart.subtotal')" width="120">
          <template #default="{ row }">
            <span style="color: #f56c6c; font-weight: bold">${{ (row.price * row.quantity).toFixed(2) }}</span>
          </template>
        </el-table-column>
        <el-table-column :label="t('common.actions')" width="80">
          <template #default="{ row }">
            <el-button type="danger" text :icon="'Delete'" @click="handleRemove(row)" />
          </template>
        </el-table-column>
      </el-table>

      <div style="display: flex; justify-content: flex-end; align-items: center; gap: 24px; margin-top: 20px; padding-top: 20px; border-top: 1px solid #eee">
        <span>{{ t('cart.total', { amount: cartStore.totalPrice.toFixed(2) }) }}</span>
        <el-button type="primary" size="large" @click="showCheckout = true">{{ t('cart.checkout', { count: cartStore.totalCount }) }}</el-button>
      </div>
    </el-card>

    <el-empty v-else :description="t('cart.empty')">
      <el-button type="primary" @click="router.push('/')">{{ t('cart.goShopping') }}</el-button>
    </el-empty>

    <el-dialog v-model="showCheckout" :title="t('cart.checkoutTitle')" width="500px">
      <el-form label-width="120px">
        <el-form-item :label="t('cart.recipientName')" required>
          <el-input v-model="orderForm.shippingName" />
        </el-form-item>
        <el-form-item :label="t('cart.phone')" required>
          <el-input v-model="orderForm.shippingPhone" />
        </el-form-item>
        <el-form-item :label="t('cart.address')" required>
          <el-input v-model="orderForm.shippingAddress" type="textarea" :rows="3" />
        </el-form-item>
        <el-form-item :label="t('cart.remark')">
          <el-input v-model="orderForm.remark" type="textarea" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="showCheckout = false">{{ t('common.cancel') }}</el-button>
        <el-button type="primary" :loading="checkoutLoading" @click="submitOrder">{{ t('cart.placeOrder') }}</el-button>
      </template>
    </el-dialog>
  </div>
</template>
