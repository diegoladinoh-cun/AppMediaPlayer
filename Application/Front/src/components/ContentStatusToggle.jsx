import { useState } from "react";
import { toast } from "sonner";
import api from "../helpers/axiosConfig.js";
import { API_URL } from "../helpers/config.js";

function ContentStatusToggle({ id, typeContent, isActive, onStatusChanged }) {
  const [isUpdating, setIsUpdating] = useState(false);

  const handleToggle = async (event) => {
    const nextStatus = event.currentTarget.checked;
    setIsUpdating(true);

    try {
      const response = await api.patch(
        `${API_URL}/content/${id}/status?typeContent=${typeContent}&isActive=${nextStatus}`
      );

      if (!response.data.success) {
        toast.error(response.data.message || "No se pudo actualizar el estado del contenido.");
        return;
      }

      onStatusChanged(nextStatus);
      toast.success(response.data.message);
    } catch (error) {
      const message =
        error.response?.data?.message ||
        error.response?.data?.error ||
        "No se pudo actualizar el estado del contenido.";
      toast.error(message);
    } finally {
      setIsUpdating(false);
    }
  };

  return (
    <div className="form-check form-switch content_status_switch">
      <input
        className="form-check-input"
        type="checkbox"
        role="switch"
        checked={isActive}
        aria-label={`${isActive ? "Desactivar" : "Activar"} contenido ${id}`}
        aria-busy={isUpdating}
        disabled={isUpdating}
        onChange={handleToggle}
      />
    </div>
  );
}

export default ContentStatusToggle;
