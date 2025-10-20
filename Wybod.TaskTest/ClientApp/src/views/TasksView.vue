<template>
    <div>
        <TaskForm @task-added="onTaskAdded" />

        <div class="flex items-center gap-3 mb-4">
            <!-- Search -->
            <input v-model="searchQuery"
                   placeholder="Search tasks..."
                   class="border rounded p-2 flex-1" />

            <!-- Sort -->
            <select v-model="sortOption" class="border rounded p-2">
                <option value="date">Sort by Date</option>
                <option value="title">Sort by Title</option>
                <option value="status">Sort by Status</option>
            </select>
        </div>

        <div class="flex gap-3 mb-4">
            <button :class="['px-3 py-1 rounded border', currentFilter === 'all' ? 'bg-blue-500 text-white' : '']"
                    @click="currentFilter = 'all'">
                All
            </button>

            <button :class="['px-3 py-1 rounded border', currentFilter === 'pending' ? 'bg-blue-500 text-white' : '']"
                    @click="currentFilter = 'pending'">
                Pending
            </button>

            <button :class="['px-3 py-1 rounded border', currentFilter === 'completed' ? 'bg-blue-500 text-white' : '']"
                    @click="currentFilter = 'completed'">
                Completed
            </button>
        </div>

        <div v-if="loading" class="text-center py-8 text-lg text-gray-600">
            Loading tasks...
        </div>

        <div v-else-if="error" class="text-center py-8 text-lg text-red-600">
            {{ error }}
        </div>

        <div v-else>
            <div v-if="tasks.length === 0" class="text-center py-8 text-lg text-gray-500">
                No tasks yet
            </div>
            <div v-else class="space-y-4">
                <Card v-for="task in filteredTasks" :key="task.id" class="cursor-pointer hover:bg-gray-50">
                    <CardHeader>
                        <div class="flex justify-between items-center">
                            <router-link :to="{ name: 'task-detail', params: { id: task.id } }"
                                         class="text-blue-600 hover:underline font-semibold">
                                {{ task.title }}
                            </router-link>

                            <span :class="[
                  'px-3 py-1 rounded-full text-xs font-bold',
                  task.isCompleted ? 'bg-green-500 text-white' : 'bg-amber-500 text-white'
                ]">
                                {{ task.isCompleted ? 'Completed' : 'Pending' }}
                            </span>
                        </div>
                        <CardDescription>{{ task.description }}</CardDescription>
                    </CardHeader>

                    <CardContent>
                        <div class="flex gap-5 text-xs text-gray-500">
                            <small>Created: {{ formatDate(task.createdAt) }}</small>
                            <small v-if="task.completedAt">Completed: {{ formatDate(task.completedAt) }}</small>
                        </div>
                        <div class="flex justify-end gap-2 mt-3">
                            <button @click="toggleStatus(task)"
                                    class="px-3 py-1 text-sm border rounded bg-gray-500 text-white rounded hover:bg-gray-500">
                                {{ task.isCompleted ? 'Mark as Pending' : 'Mark as Completed' }}
                            </button>

                            <button @click.stop="deleteTask(task.id)"
                                    class="mt-2 ml-2 px-3 py-1 text-sm bg-red-500 text-white rounded hover:bg-red-600">
                                Delete
                            </button>
                        </div>
                    </CardContent>
                </Card>
            </div>
        </div>
    </div>
</template>

<script setup lang="ts">
    import { ref, onMounted, computed } from 'vue'
    import Card from '@/components/ui/Card.vue'
    import CardHeader from '@/components/ui/CardHeader.vue'
    import CardDescription from '@/components/ui/CardDescription.vue'
    import CardContent from '@/components/ui/CardContent.vue'
    import TaskForm from '@/components/TaskForm.vue'


    interface TaskItem {
        id: string
        title: string
        description: string
        isCompleted: boolean
        createdAt: string
        completedAt?: string
    }

    const tasks = ref<TaskItem[]>([])
    const loading = ref(true)
    const error = ref<string | null>(null)

    const currentFilter = ref<'all' | 'pending' | 'completed'>('all');

    const searchQuery = ref('');
    const sortOption = ref<'date' | 'title' | 'status'>('date');

    const filteredTasks = computed(() => {
        // Status Filter
        let result = tasks.value;
        if (currentFilter.value === 'completed') {
            result = result.filter(t => t.isCompleted);
        } else if (currentFilter.value === 'pending') {
            result = result.filter(t => !t.isCompleted);
        }

        // Search Filter
        if (searchQuery.value.trim() !== '') {
            const q = searchQuery.value.toLowerCase();
            result = result.filter(t =>
                t.title.toLowerCase().includes(q) ||
                t.description.toLowerCase().includes(q)
            );
        }

        // Sorting
        if (sortOption.value === 'title') {
            result = [...result].sort((a, b) => a.title.localeCompare(b.title));
        } else if (sortOption.value === 'status') {
            result = [...result].sort((a, b) => Number(b.isCompleted) - Number(a.isCompleted));
        } else {
            // default: date sort (newest first)
            result = [...result].sort(
                (a, b) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime()
            );
        }

        return result;
    });

    const onTaskAdded = (newTask: TaskItem) => {
        tasks.value.unshift(newTask)
    }

    const toggleStatus = async (task: TaskItem) => {
        task.isCompleted = !task.isCompleted
        await fetch(`/api/tasks/${task.id}`, {
            method: 'PUT',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(task)
        })
    }

    const fetchTasks = async () => {
        try {
            const response = await fetch('/api/tasks')
            if (!response.ok) throw new Error('Failed to fetch tasks')
            tasks.value = await response.json()
        } catch (err) {
            error.value = (err as Error).message
        } finally {
            loading.value = false
        }
    }

    const deleteTask = async (id: string) => {
        const confirmDelete = confirm("Are you sure you want to delete this task?");
        if (!confirmDelete) return;
        const response = await fetch(`/api/tasks/${id}`, {
            method: 'DELETE'
        });

        if (response.ok) {
            tasks.value = tasks.value.filter(t => t.id !== id);
        }
    };

    const formatDate = (dateString: string): string =>
        new Date(dateString).toLocaleString()

    onMounted(fetchTasks)
</script>