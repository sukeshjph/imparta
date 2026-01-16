import type { Task, TaskStatus } from '../../types';

import { useState } from 'react';

interface UseTaskFormProps {
    task?: Task;
    onSubmit: (title: string, description: string, status?: TaskStatus) => void;
}

export function useTaskForm({ task, onSubmit }: UseTaskFormProps) {
    const [title, setTitle] = useState(task?.title ?? '');
    const [description, setDescription] = useState(task?.description ?? '');
    const [status, setStatus] = useState<TaskStatus>(task?.status ?? 'Pending');

    const handleSubmit = (e: React.FormEvent) => {
        e.preventDefault();
        if (!title.trim()) return;
        onSubmit(title.trim(), description.trim(), task ? status : undefined);
    };

    const isFormValid = title.trim().length > 0;

    return {
        title,
        setTitle,
        description,
        setDescription,
        status,
        setStatus,
        handleSubmit,
        isFormValid,
    };
}
