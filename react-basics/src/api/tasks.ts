
const API_URL = "http://localhost:5051";

// task data coming from c# api
export interface TaskItem {
  id: number;
  title: string;
  assignedTo: string;
  completed: boolean;
}

// getting all tasks
export async function getTasks(): Promise<TaskItem[]> {
  const response = await fetch(`${API_URL}/tasks`);

  if (!response.ok) {
    throw new Error("Failed to load tasks");
  }

  return response.json();
}

// adding a new task
export async function createTask(
  task: Pick<TaskItem, "title" | "assignedTo">
): Promise<TaskItem> {
  const response = await fetch(`${API_URL}/tasks`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify({
      title: task.title,
      assignedTo: task.assignedTo,
    }),
  });

  if (!response.ok) {
    throw new Error("Failed to add task");
  }

  return response.json();
}

// marking task as completed
export async function completeTask(id: number): Promise<void> {
  const response = await fetch(`${API_URL}/tasks/${id}/complete`, {
    method: "PATCH",
  });

  if (!response.ok) {
    throw new Error("Failed to complete task");
  }
}

// deleting task
export async function deleteTask(id: number): Promise<void> {
  const response = await fetch(`${API_URL}/tasks/${id}`, {
    method: "DELETE",
  });

  if (!response.ok) {
    throw new Error("Failed to delete task");
  }
}
