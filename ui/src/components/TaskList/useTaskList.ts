import type { Task, TaskStatus } from '../../types';

interface UseTaskListProps {
    onStatusChange: (id: string, status: TaskStatus) => void;
}

export function useTaskList({ onStatusChange }: UseTaskListProps) {
    const getStatusClass = (status: TaskStatus) => {
        switch (status) {
            case 'Pending': return 'status-pending';
            case 'InProgress': return 'status-in-progress';
            case 'Completed': return 'status-completed';
        }
    };

    const formatStatus = (status: TaskStatus) => {
        if (status === 'InProgress') return 'In Progress';
        return status;
    };

    const cycleStatus = (task: Task) => {
        const nextStatus: Record<TaskStatus, TaskStatus> = {
            Pending: 'InProgress',
            InProgress: 'Completed',
            Completed: 'Pending',
        };
        onStatusChange(task.id, nextStatus[task.status]);
    };

    return {
        getStatusClass,
        formatStatus,
        cycleStatus,
    };
}
