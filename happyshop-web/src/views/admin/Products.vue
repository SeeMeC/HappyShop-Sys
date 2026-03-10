<script setup>
import { ref, onMounted } from 'vue'
import { productApi, categoryApi } from '../../api'
import { ElMessage, ElMessageBox } from 'element-plus'
import { useI18n } from 'vue-i18n'

const { t } = useI18n()
const products = ref([])
const categories = ref([])
const total = ref(0)
const loading = ref(false)
const query = ref({ page: 1, pageSize: 10, keyword: '', categoryId: null })

const showDialog = ref(false)
const dialogTitle = ref('')
const formLoading = ref(false)
const form = ref({
  id: null, categoryId: null, name: '', description: '', price: 0, stock: 0,
  imageUrl: '', tags: [], status: 'active'
})

async function fetchProducts() {
  loading.value = true
  try {
    const params = { ...query.value }
    if (!params.categoryId) delete params.categoryId
    if (!params.keyword) delete params.keyword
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

function handleAdd() {
  form.value = { id: null, categoryId: null, name: '', description: '', price: 0, stock: 0, imageUrl: '', tags: [], status: 'active' }
  dialogTitle.value = t('admin.products.addProduct')
  showDialog.value = true
}

function handleEdit(row) {
  form.value = { id: row.id, categoryId: row.categoryId, name: row.name, description: row.description || '', price: row.price, stock: row.stock, imageUrl: row.imageUrl || '', tags: row.tags || [], status: row.status }
  dialogTitle.value = t('admin.products.editProduct')
  showDialog.value = true
}

async function handleSubmit() {
  if (!form.value.name || !form.value.categoryId) { ElMessage.warning(t('admin.products.nameRequired')); return }
  formLoading.value = true
  try {
    if (form.value.id) {
      await productApi.update(form.value.id, form.value)
    } else {
      await productApi.create(form.value)
    }
    ElMessage.success(t('common.saved'))
    showDialog.value = false
    fetchProducts()
  } catch { } finally {
    formLoading.value = false
  }
}

async function handleDelete(row) {
  await ElMessageBox.confirm(t('admin.products.deleteConfirm', { name: row.name }), t('common.confirm'))
  try {
    await productApi.delete(row.id)
    ElMessage.success(t('common.deleted'))
    fetchProducts()
  } catch { }
}

onMounted(() => {
  fetchProducts()
  fetchCategories()
})
</script>

<template>
  <div>
    <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px">
      <h2 style="margin: 0">{{ t('admin.products.title') }}</h2>
      <el-button type="primary" :icon="'Plus'" @click="handleAdd">{{ t('admin.products.addProduct') }}</el-button>
    </div>

    <el-card style="margin-bottom: 16px">
      <div style="display: flex; gap: 12px">
        <el-input v-model="query.keyword" :placeholder="t('common.search') + '...'" clearable style="width: 250px" @keyup.enter="fetchProducts" @clear="fetchProducts" />
        <el-select v-model="query.categoryId" :placeholder="t('product.category')" clearable @change="fetchProducts" style="width: 180px">
          <el-option v-for="cat in categories" :key="cat.id" :label="cat.name" :value="cat.id" />
        </el-select>
        <el-button type="primary" @click="fetchProducts">{{ t('common.search') }}</el-button>
      </div>
    </el-card>

    <el-card>
      <el-table :data="products" v-loading="loading">
        <el-table-column prop="id" :label="t('common.id')" width="70" />
        <el-table-column :label="t('product.image')" width="80">
          <template #default="{ row }">
            <img v-if="row.imageUrl" :src="row.imageUrl" style="width: 40px; height: 40px; object-fit: cover; border-radius: 4px" />
          </template>
        </el-table-column>
        <el-table-column prop="name" :label="t('common.name')" min-width="150" />
        <el-table-column prop="categoryName" :label="t('product.category')" width="120" />
        <el-table-column prop="price" :label="t('common.price')" width="100">
          <template #default="{ row }">${{ row.price }}</template>
        </el-table-column>
        <el-table-column prop="stock" :label="t('common.stockLabel')" width="80" />
        <el-table-column prop="salesCount" :label="t('common.salesLabel')" width="80" />
        <el-table-column :label="t('common.status')" width="100">
          <template #default="{ row }">
            <el-tag :type="row.status === 'active' ? 'success' : 'danger'" size="small">{{ row.status === 'active' ? t('common.active') : t('common.inactive') }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column :label="t('common.actions')" width="160" fixed="right">
          <template #default="{ row }">
            <el-button text type="primary" size="small" @click="handleEdit(row)">{{ t('common.edit') }}</el-button>
            <el-button text type="danger" size="small" @click="handleDelete(row)">{{ t('common.delete') }}</el-button>
          </template>
        </el-table-column>
      </el-table>
      <div style="display: flex; justify-content: center; margin-top: 16px" v-if="total > query.pageSize">
        <el-pagination v-model:current-page="query.page" :page-size="query.pageSize" :total="total" layout="prev, pager, next" @current-change="fetchProducts" />
      </div>
    </el-card>

    <el-dialog v-model="showDialog" :title="dialogTitle" width="600px">
      <el-form label-width="100px">
        <el-form-item :label="t('product.category')" required>
          <el-select v-model="form.categoryId" :placeholder="t('product.selectCategory')" style="width: 100%">
            <el-option v-for="cat in categories" :key="cat.id" :label="cat.name" :value="cat.id" />
          </el-select>
        </el-form-item>
        <el-form-item :label="t('common.name')" required>
          <el-input v-model="form.name" />
        </el-form-item>
        <el-form-item :label="t('common.description')">
          <el-input v-model="form.description" type="textarea" :rows="3" />
        </el-form-item>
        <el-form-item :label="t('common.price')">
          <el-input-number v-model="form.price" :min="0" :precision="2" style="width: 200px" />
        </el-form-item>
        <el-form-item :label="t('common.stockLabel')">
          <el-input-number v-model="form.stock" :min="0" style="width: 200px" />
        </el-form-item>
        <el-form-item :label="t('product.imageUrl')">
          <el-input v-model="form.imageUrl" />
        </el-form-item>
        <el-form-item :label="t('product.tags')">
          <el-select v-model="form.tags" multiple filterable allow-create default-first-option :placeholder="t('product.addTags')" style="width: 100%" />
        </el-form-item>
        <el-form-item :label="t('common.status')" v-if="form.id">
          <el-select v-model="form.status">
            <el-option :label="t('common.active')" value="active" />
            <el-option :label="t('common.inactive')" value="inactive" />
          </el-select>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="showDialog = false">{{ t('common.cancel') }}</el-button>
        <el-button type="primary" :loading="formLoading" @click="handleSubmit">{{ t('common.save') }}</el-button>
      </template>
    </el-dialog>
  </div>
</template>
