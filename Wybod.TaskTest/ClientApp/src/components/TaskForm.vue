<template>
    <form @submit.prevent="addTask" class="flex gap-2 mb-5">
        <input v-model="title"
               type="text"
               placeholder="Task title"
               class="border rounded p-2 flex-1"
               required />
        <input v-model="description"
               type="text"
               placeholder="Description"
               class="border rounded p-2 flex-1" />
        <button type="submit" class="bg-blue-600 text-white px-4 py-2 rounded">
            Add
        </button>
    </form>
</template>

<script setup lang="ts">
import { ref } from 'vue'

const title = ref('')
const description = ref('')

const emit = defineEmits(['task-added'])

const addTask = async () => {
  const response = await fetch('/api/tasks', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ title: title.value, description: description.value })
  })

  if (response.ok) {
    const newTask = await response.json()
    emit('task-added', newTask) // send new task back to parent
    title.value = ''
    description.value = ''
  }
}
</script>
