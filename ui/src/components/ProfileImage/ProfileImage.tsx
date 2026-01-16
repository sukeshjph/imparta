import { useFileUpload } from './useFileUpload';

interface ProfileImageProps {
    imageUrl: string | null;
    onUpload: (file: File) => void;
}

export function ProfileImage({ imageUrl, onUpload }: ProfileImageProps) {
    const { inputRef, handleClick, handleChange } = useFileUpload({ onUpload });

    return (
        <div className="profile-image" onClick={handleClick}>
            {imageUrl ? (
                <img src={imageUrl} alt="Profile" />
            ) : (
                <div className="profile-placeholder">
                    <span>+</span>
                    <small>Add Photo</small>
                </div>
            )}
            <input
                ref={inputRef}
                type="file"
                accept="image/*"
                onChange={handleChange}
                hidden
            />
        </div>
    );
}
