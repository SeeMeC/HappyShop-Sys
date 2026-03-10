import { createApp } from 'vue'
import { createPinia } from 'pinia'
import ElementPlus from 'element-plus'
import 'element-plus/dist/index.css'
import zhTwLocale from 'element-plus/es/locale/lang/zh-tw'
import zhCnLocale from 'element-plus/es/locale/lang/zh-cn'
import enLocale from 'element-plus/es/locale/lang/en'
import thLocale from 'element-plus/es/locale/lang/th'
import * as ElementPlusIconsVue from '@element-plus/icons-vue'
import App from './App.vue'
import router from './router'
import i18n from './i18n'

const localeMap = {
  'zh-TW': zhTwLocale,
  'zh-CN': zhCnLocale,
  'en': enLocale,
  'th': thLocale
}

const savedLocale = localStorage.getItem('locale') || 'zh-TW'

const app = createApp(App)
app.use(createPinia())
app.use(router)
app.use(i18n)
app.use(ElementPlus, { locale: localeMap[savedLocale] || zhTwLocale })

for (const [key, component] of Object.entries(ElementPlusIconsVue)) {
  app.component(key, component)
}

app.mount('#app')
