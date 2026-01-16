import type { Task, TaskStatus } from '../../types';

import { useTaskList } from './useTaskList';

interface TaskListProps {
    tasks: Task[];
    onEdit: (task: Task) => void;
    onDelete: (id: string) => void;
    onStatusChange: (id: string, status: TaskStatus) => void;
}

export function TaskList({ tasks, onEdit, onDelete, onStatusChange }: TaskListProps) {
    const { getStatusClass, formatStatus, cycleStatus } = useTaskList({ onStatusChange });

    if (tasks.length === 0) {
        return (
            <div className="empty-state">
                <p>No tasks yet. Add one above!</p>
            </div>
        );
    }

    return (
        <ul className="task-list">
            {tasks.map(task => (
                <li key={task.id} className={`task-item ${task.status === 'Completed' ? 'completed' : ''}`}>
                    <div className="task-content">
                        <div className="task-header">
                            <h4 className="task-title">{task.title}</h4>
                            <span
                                className={`status-badge ${getStatusClass(task.status)}`}
                                onClick={() => cycleStatus(task)}
                                title="Click to change status"
                            >
                                {formatStatus(task.status)}
                            </span>
                        </div>
                        {task.description && (
                            <p className="task-description">{task.description}</p>
                        )}
                    </div>
                    <div className="task-actions">
                        <button
                            className="btn-icon"
                            onClick={() => onEdit(task)}
                            title="Edit task"
                        >
                            Edit
                        </button>
                        <button
                            className="btn-icon btn-danger"
                            onClick={() => onDelete(task.id)}
                            title="Delete task"
                        >
                            Delete
                        </button>
                    </div>
                </li>
            ))}
        </ul>
    );
}
