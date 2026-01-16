import './App.css';

import { Header } from './components/Header';
import { TaskBody } from './components/TaskBody';
import { useApp } from './hooks/useApp';

function App() {
  const {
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
  } = useApp();

  if (loading) {
    return <div className="loading">Loading...</div>;
  }

  return (
    <div className="app">
      <Header
        profileImageUrl={profileImageUrl}
        tasks={tasks}
        onImageUpload={handleImageUpload}
      />
      <TaskBody
        error={error}
        showForm={showForm}
        editingTask={editingTask}
        tasks={tasks}
        onDismissError={handleDismissError}
        onShowForm={handleShowForm}
        onAddTask={handleAddTask}
        onUpdateTask={handleUpdateTask}
        onCancel={handleCancel}
        onEdit={handleEdit}
        onDelete={handleDeleteTask}
        onStatusChange={handleStatusChange}
      />
    </div>
  );
}

export default App;
