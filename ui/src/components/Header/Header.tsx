import { ProfileImage } from '../ProfileImage';
import { StatusCounters } from '../StatusCounters';
import type { Task } from '../../types';

interface HeaderProps {
    profileImageUrl: string | null;
    tasks: Task[];
    onImageUpload: (file: File) => void;
}

export function Header({ profileImageUrl, tasks, onImageUpload }: HeaderProps) {
    return (
        <header className="header">
            <ProfileImage imageUrl={profileImageUrl} onUpload={onImageUpload} />
            <div className="header-content">
                <h1>Task Manager</h1>
                <StatusCounters tasks={tasks} />
            </div>
        </header>
    );
}
