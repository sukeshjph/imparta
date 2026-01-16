import type { Task } from '../../types';

interface StatusCountersProps {
    tasks: Task[];
}

export function StatusCounters({ tasks }: StatusCountersProps) {
    const counts = tasks.reduce(
        (acc, task) => {
            acc[task.status] = (acc[task.status] || 0) + 1;
            return acc;
        },
        {} as Record<string, number>
    );

    const statusConfig = [
        { status: 'Pending', label: 'Pending', className: 'pending' },
        { status: 'InProgress', label: 'In Progress', className: 'in-progress' },
        { status: 'Completed', label: 'Completed', className: 'completed' },
    ];

    return (
        <div className="status-counters">
            {statusConfig.map(({ status, label, className }) => (
                <div key={status} className={`counter ${className}`}>
                    <span className="count">{counts[status] || 0}</span>
                    <span className="label">{label}</span>
                </div>
            ))}
        </div>
    );
}
