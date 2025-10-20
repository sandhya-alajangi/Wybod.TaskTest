import { createRouter, createWebHistory } from 'vue-router'
import DefaultLayout from '@/layouts/DefaultLayout.vue'
import TasksView from '@/views/TasksView.vue'


const router = createRouter({
    history: createWebHistory(),
    routes: [
        {
            path: '/',
            component: DefaultLayout,
            children: [
                {
                    path: '',
                    name: 'tasks',
                    component: TasksView
                },
                {
                    path: 'tasks/:id', 
                    name: 'task-detail',
                    component: () => import('@/views/TaskDetailsView.vue')
                }
            ]
        }
    ]
})

export default router
