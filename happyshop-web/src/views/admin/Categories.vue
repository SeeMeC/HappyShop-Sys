<script setup>
import { ref, onMounted } from 'vue'
import { categoryApi } from '../../api'
import { ElMessage, ElMessageBox } from 'element-plus'
import { useI18n } from 'vue-i18n'

const { t } = useI18n()
const categories = ref([])
const loading = ref(false)
const showDialog = ref(false)
const dialogTitle = ref('')
const formLoading = ref(false)
const form = ref({ id: null, name: '', description: '', parentId: null, sortOrder: 0 })

async function fetchCategories() {
  loading.value = true
  try {
    const res = await categoryApi.getTree()
    categories.value = res.data
  } catch { } finally {
    loading.value = false
  }
}

function handleAdd() {
  form.value = { id: null, name: '', description: '', parentId: null, sortOrder: 0 }
  dialogTitle.value = t('admin.categories.addCategory')
  showDialog.value = true
}

function handleEdit(row) {
  form.value = { id: row.id, name: row.name, description: row.description || '', parentId: row.parentId, sortOrder: row.sortOrder }
  dialogTitle.value = t('admin.categories.editCategory')
  showDialog.value = true
}

async function handleSubmit() {
  if (!form.value.name) { ElMessage.warning(t('admin.categories.nameRequired')); return }
  formLoading.value = true
  try {
    if (form.value.id) {
      await categoryApi.update(form.value.id, form.value)
    } else {
      await categoryApi.create(form.value)
    }
    ElMessage.success(t('common.saved'))
    showDialog.value = false
    fetchCategories()
  } catch { } finally {
    formLoading.value = false
  }
}

async function handleDelete(row) {
  await ElMessageBox.confirm(t('admin.categories.deleteConfirm', { name: row.name }), t('common.confirm'))
  try {
    await categoryApi.delete(row.id)
    ElMessage.success(t('common.deleted'))
    fetchCategories()
  } catch { }
}

onMounted(fetchCategories)
</script>

<template>
  <div>
    <div style="display: flex; justify-content: space-between; margin-bottom: 16px">
      <h2 style="margin: 0">{{ t('admin.categories.title') }}</h2>
      <el-button type="primary" :icon="'Plus'" @click="handleAdd">{{ t('admin.categories.addCategory') }}</el-button>
    </div>
    <el-card>
      <el-table :data="categories" row-key="id" v-loading="loading" default-expand-all>
        <el-table-column prop="id" :label="t('common.id')" width="80" />
        <el-table-column prop="name" :label="t('common.name')" />
        <el-table-column prop="description" :label="t('common.description')" />
        <el-table-column prop="sortOrder" :label="t('admin.categories.sortOrder')" width="80" />
        <el-table-column :label="t('common.status')" width="100">
          <template #default="{ row }">
            <el-tag :type="row.isActive ? 'success' : 'danger'" size="small">{{ row.isActive ? t('common.active') : t('common.inactive') }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column :label="t('common.actions')" width="160">
          <template #default="{ row }">
            <el-button text type="primary" size="small" @click="handleEdit(row)">{{ t('common.edit') }}</el-button>
            <el-button text type="danger" size="small" @click="handleDelete(row)">{{ t('common.delete') }}</el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <el-dialog v-model="showDialog" :title="dialogTitle" width="500px">
      <el-form label-width="100px">
        <el-form-item :label="t('common.name')" required>
          <el-input v-model="form.name" />
        </el-form-item>
        <el-form-item :label="t('common.description')">
          <el-input v-model="form.description" type="textarea" />
        </el-form-item>
        <el-form-item :label="t('admin.categories.sortOrder')">
          <el-input-number v-model="form.sortOrder" :min="0" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="showDialog = false">{{ t('common.cancel') }}</el-button>
        <el-button type="primary" :loading="formLoading" @click="handleSubmit">{{ t('common.save') }}</el-button>
      </template>
    </el-dialog>
  </div>
</template>
