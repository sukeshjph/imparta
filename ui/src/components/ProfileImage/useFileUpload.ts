import { useRef } from 'react';

interface UseFileUploadProps {
    onUpload: (file: File) => void;
}

export function useFileUpload({ onUpload }: UseFileUploadProps) {
    const inputRef = useRef<HTMLInputElement>(null);

    const handleClick = () => {
        inputRef.current?.click();
    };

    const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
        const file = e.target.files?.[0];
        if (file) {
            onUpload(file);
        }
    };

    return {
        inputRef,
        handleClick,
        handleChange,
    };
}
