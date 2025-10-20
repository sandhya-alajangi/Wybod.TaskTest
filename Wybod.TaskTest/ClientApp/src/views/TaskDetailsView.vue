<template>
    <div class="p-4">
        <div v-if="loading" class="text-center py-8 text-lg text-gray-600">
            Loading task...
        </div>

        <div v-else-if="error" class="text-center py-8 text-lg text-red-600">
            {{ error }}
        </div>

        <div v-else-if="task" class="space-y-3">
            <h2 class="text-2xl font-bold">{{ task.title }}</h2>
            <p class="text-gray-700">{{ task.description }}</p>
            <p class="text-sm text-gray-500">Created: {{ formatDate(task.createdAt) }}</p>
            <p v-if="task.completedAt" class="text-sm text-gray-500">
                Completed: {{ formatDate(task.completedAt) }}
            </p>
            <span :class="[
          'inline-block mt-2 px-3 py-1 rounded-full text-xs font-bold',
          task.isCompleted ? 'bg-green-500 text-white' : 'bg-amber-500 text-white'
        ]">
                {{ task.isCompleted ? 'Completed' : 'Pending' }}
            </span>

            <router-link to="/" class="block mt-4 text-blue-600 underline">
                ← Back to all tasks
            </router-link>
        </div>
    </div>
</template>

<script setup lang="ts">
    import { ref, onMounted } from 'vue'
    import { useRoute } from 'vue-router'

    interface TaskItem {
        id: string
        title: string
        description: string
        isCompleted: boolean
        createdAt: string
        completedAt?: string
    }

    const route = useRoute()
    const task = ref<TaskItem | null>(null)
    const loading = ref(true)
    const error = ref<string | null>(null)

    const fetchTask = async () => {
        try {
            const response = await fetch(`/api/tasks/${route.params.id}`)
            if (!response.ok) throw new Error('Failed to fetch task')
            task.value = await response.json()
        } catch (err) {
            error.value = (err as Error).message
        } finally {
            loading.value = false
        }
    }

    const formatDate = (dateString: string): string =>
        new Date(dateString).toLocaleString()

    onMounted(fetchTask)
</script>
