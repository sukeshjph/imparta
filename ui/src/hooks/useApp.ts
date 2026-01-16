import type { Task, TaskStatus } from '../types';
import { profileApi, taskApi } from '../api';
import { useEffect, useState } from 'react';

export function useApp() {
    const [tasks, setTasks] = useState<Task[]>([]);
    const [profileImageUrl, setProfileImageUrl] = useState<string | null>(null);
    const [showForm, setShowForm] = useState(false);
    const [editingTask, setEditingTask] = useState<Task | null>(null);
    const [error, setError] = useState<string | null>(null);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        loadData();
    }, []);

    const loadData = async () => {
        try {
            setLoading(true);
            const [tasksData, imageUrl] = await Promise.all([
                taskApi.getAll(),
                profileApi.getImage(),
            ]);
            setTasks(tasksData);
            if (imageUrl) {
                setProfileImageUrl(`http://localhost:5000${imageUrl}`);
            }
        } catch {
            setError('Failed to load data. Is the API running?');
        } finally {
            setLoading(false);
        }
    };

    const handleImageUpload = async (file: File) => {
        try {
            const imageUrl = await profileApi.uploadImage(file);
            setProfileImageUrl(imageUrl);
        } catch {
            setError('Failed to upload image');
        }
    };

    const handleAddTask = async (title: string, description: string) => {
        try {
            const newTask = await taskApi.create({ title, description: description || undefined });
            setTasks(prev => [newTask, ...prev]);
            setShowForm(false);
            setError(null);
        } catch {
            setError('Failed to create task');
        }
    };

    const handleUpdateTask = async (title: string, description: string, status?: TaskStatus) => {
        if (!editingTask) return;

        try {
            const updated = await taskApi.update(editingTask.id, {
                title,
                description: description || undefined,
                status: status || editingTask.status,
            });
            setTasks(prev => prev.map(t => (t.id === updated.id ? updated : t)));
            setEditingTask(null);
            setError(null);
        } catch {
            setError('Failed to update task');
        }
    };

    const handleDeleteTask = async (id: string) => {
        if (!confirm('Delete this task?')) return;

        try {
            await taskApi.delete(id);
            setTasks(prev => prev.filter(t => t.id !== id));
            setError(null);
        } catch {
            setError('Failed to delete task');
        }
    };

    const handleStatusChange = async (id: string, status: TaskStatus) => {
        try {
            const updated = await taskApi.updateStatus(id, status);
            setTasks(prev => prev.map(t => (t.id === updated.id ? updated : t)));
            setError(null);
        } catch {
            setError('Failed to update status');
        }
    };

    const handleCancel = () => {
        setShowForm(false);
        setEditingTask(null);
    };

    const handleEdit = (task: Task) => {
        setEditingTask(task);
        setShowForm(false);
    };

    const handleShowForm = () => {
        setShowForm(true);
    };

    const handleDismissError = () => {
        setError(null);
    };

    return {
        tasks,
        profileImageUrl,
        showForm,
        editingTask,
        error,
        loading,
        handleImageUpload,
        handleAddTask,
        handleUpdateTask,
        handleDeleteTask,
        handleStatusChange,
        handleCancel,
        handleEdit,
        handleShowForm,
        handleDismissError,
    };
}
