import { useState } from "react";
import { toast } from "sonner";
import api from "../helpers/axiosConfig.js";
import { API_URL } from "../helpers/config.js";

function ModalEditContent({ content, onContentUpdated }) {
  const idModal = `editContentModal${content.ctoIdContenidoPk}`;
  const hasBanner = [1, 3].includes(content.ctoTipoContenidoFk);
  const canEditDuration = content.ctoTipoContenidoFk === 1;
  const [title, setTitle] = useState(content.ctoTitulo ?? "");
  const [description, setDescription] = useState(content.ctoTextoBanner ?? "");
  const [duration, setDuration] = useState(content.ctoDurationBanner ?? "");
  const [isSubmitting, setIsSubmitting] = useState(false);

  const resetForm = () => {
    setTitle(content.ctoTitulo ?? "");
    setDescription(content.ctoTextoBanner ?? "");
    setDuration(content.ctoDurationBanner ?? "");
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setIsSubmitting(true);

    try {
      const formData = new FormData();
      formData.append("CtoTitulo", title);
      if (hasBanner) formData.append("CtoTextoBanner", description);
      if (canEditDuration) {
        formData.append("CtoDurationBanner", String(duration));
      }

      const response = await api.put(
        `${API_URL}/Content/${content.ctoIdContenidoPk}`,
        formData
      );

      if (!response.data.success) {
        toast.error(response.data.message || "No se pudo actualizar el contenido.");
        return;
      }

      const updatedFields = { ctoTitulo: title };
      if (hasBanner) updatedFields.ctoTextoBanner = description;
      if (canEditDuration) updatedFields.ctoDurationBanner = Number(duration);
      onContentUpdated(updatedFields);

      const modalElement = document.getElementById(idModal);
      modalElement
        ?.querySelector('[data-bs-dismiss="modal"]')
        ?.click();

      toast.success(response.data.message);
    } catch (error) {
      const responseData = error.response?.data;
      const message =
        (typeof responseData === "string" && responseData) ||
        responseData?.message ||
        responseData?.error ||
        "No se pudo actualizar el contenido.";
      toast.error(message);
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <>
      <button
        className="btn btn-sm btn-outline-primary content_action_button"
        type="button"
        data-bs-toggle="modal"
        data-bs-target={`#${idModal}`}
        aria-label={`Editar contenido ${content.ctoIdContenidoPk}`}
        onClick={resetForm}
      >
        <i className="bx bx-edit-alt content_action_icon" aria-hidden="true" />
      </button>

      <article className="modal" tabIndex="-1" id={idModal}>
        <div className="modal-dialog">
          <form className="modal-content" onSubmit={handleSubmit}>
            <header className="modal-header">
              <h4 className="modal-title w-100 text-center">
                Editar contenido {content.ctoIdContenidoPk}
              </h4>
            </header>

            <section className="modal-body">
              <div className="col-lg-12 mt-2">
                <label className="form-label" htmlFor={`${idModal}-title`}>
                  Título <code>*</code>
                </label>
                <input
                  id={`${idModal}-title`}
                  type="text"
                  className="form-control"
                  value={title}
                  onChange={(e) => setTitle(e.target.value)}
                  required
                />
              </div>

              {hasBanner && (
                <div className="col-lg-12 mt-2">
                  <label
                    className="form-label"
                    htmlFor={`${idModal}-description`}
                  >
                    Descripción
                  </label>
                  <textarea
                    id={`${idModal}-description`}
                    className="form-control"
                    value={description}
                    maxLength={255}
                    onChange={(e) => setDescription(e.target.value)}
                  />
                </div>
              )}

              {canEditDuration && (
                <div className="col-lg-12 mt-2">
                  <label
                    className="form-label"
                    htmlFor={`${idModal}-duration`}
                  >
                    Duración (segundos) <code>*</code>
                  </label>
                  <input
                    id={`${idModal}-duration`}
                    type="number"
                    className="form-control"
                    min="1"
                    step="1"
                    value={duration}
                    onChange={(e) => setDuration(e.target.value)}
                    required
                  />
                </div>
              )}
            </section>

            <footer className="modal-footer">
              <button
                type="button"
                className="btn btn-secondary"
                data-bs-dismiss="modal"
              >
                Cancelar
              </button>
              <button
                type="submit"
                className="btn btn-outline-primary"
                disabled={isSubmitting}
              >
                {isSubmitting ? "Guardando..." : "Guardar cambios"}
              </button>
            </footer>
          </form>
        </div>
      </article>
    </>
  );
}

export default ModalEditContent;
