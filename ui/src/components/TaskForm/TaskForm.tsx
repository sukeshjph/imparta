import type { Task, TaskStatus } from '../../types';

import { useTaskForm } from './useTaskForm';

interface TaskFormProps {
    task?: Task;
    onSubmit: (title: string, description: string, status?: TaskStatus) => void;
    onCancel: () => void;
}

export function TaskForm({ task, onSubmit, onCancel }: TaskFormProps) {
    const {
        title,
        setTitle,
        description,
        setDescription,
        status,
        setStatus,
        handleSubmit,
        isFormValid,
    } = useTaskForm({ task, onSubmit });

    return (
        <form className="task-form" onSubmit={handleSubmit}>
            <h3>{task ? 'Edit Task' : 'Add New Task'}</h3>

            <div className="form-group">
                <label htmlFor="title">Title *</label>
                <input
                    id="title"
                    type="text"
                    value={title}
                    onChange={e => setTitle(e.target.value)}
                    placeholder="What needs to be done?"
                    autoFocus
                />
            </div>

            <div className="form-group">
                <label htmlFor="description">Description</label>
                <textarea
                    id="description"
                    value={description}
                    onChange={e => setDescription(e.target.value)}
                    placeholder="Add details (optional)"
                    rows={3}
                />
            </div>

            {task && (
                <div className="form-group">
                    <label htmlFor="status">Status</label>
                    <select
                        id="status"
                        value={status}
                        onChange={e => setStatus(e.target.value as TaskStatus)}
                    >
                        <option value="Pending">Pending</option>
                        <option value="InProgress">In Progress</option>
                        <option value="Completed">Completed</option>
                    </select>
                </div>
            )}

            <div className="form-actions">
                <button type="button" className="btn-secondary" onClick={onCancel}>
                    Cancel
                </button>
                <button type="submit" className="btn-primary" disabled={!isFormValid}>
                    {task ? 'Save Changes' : 'Add Task'}
                </button>
            </div>
        </form>
    );
}
