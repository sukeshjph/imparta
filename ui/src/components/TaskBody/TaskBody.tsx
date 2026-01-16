import type { Task, TaskStatus } from '../../types';

import { TaskForm } from '../TaskForm';
import { TaskList } from '../TaskList';

interface TaskBodyProps {
    error: string | null;
    showForm: boolean;
    editingTask: Task | null;
    tasks: Task[];
    onDismissError: () => void;
    onShowForm: () => void;
    onAddTask: (title: string, description: string) => void;
    onUpdateTask: (title: string, description: string, status?: TaskStatus) => void;
    onCancel: () => void;
    onEdit: (task: Task) => void;
    onDelete: (id: string) => void;
    onStatusChange: (id: string, status: TaskStatus) => void;
}

export function TaskBody({
    error,
    showForm,
    editingTask,
    tasks,
    onDismissError,
    onShowForm,
    onAddTask,
    onUpdateTask,
    onCancel,
    onEdit,
    onDelete,
    onStatusChange,
}: TaskBodyProps) {
    return (
        <main className="main">
            {error && (
                <div className="error-banner">
                    {error}
                    <button onClick={onDismissError}>Dismiss</button>
                </div>
            )}

            {(showForm || editingTask) ? (
                <TaskForm
                    key={editingTask?.id || 'new-task'}
                    task={editingTask || undefined}
                    onSubmit={editingTask ? onUpdateTask : onAddTask}
                    onCancel={onCancel}
                />
            ) : (
                <button className="btn-primary btn-add" onClick={onShowForm}>
                    + Add New Task
                </button>
            )}

            <TaskList
                tasks={tasks}
                onEdit={onEdit}
                onDelete={onDelete}
                onStatusChange={onStatusChange}
            />
        </main>
    );
}
