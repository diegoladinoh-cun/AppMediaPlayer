import { API_URL } from "../helpers/config.js";
import { toast } from "sonner";
import api from "../helpers/axiosConfig.js";

function ModalDelete({ id }) {
  const idModal = `deleteContentModal${id}`;

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      const response = await api.delete(`${API_URL}/Content/${id}`);
      if (!response.data.success) {
        toast.error(<h6 className="mb-0">{response.data.message}</h6>);
        return;
      }

      toast.success(
        <h6 className="mb-0">
          <b>{response.data.message}</b>
        </h6>
      );
      setTimeout(() => window.location.reload(), 1000);
    } catch (error) {
      console.error("Error al eliminar el contenido", error);
      toast.error(<h6 className="mb-0">No se pudo eliminar el registro</h6>);
    }
  };

  return (
    <>
      <button
        className="btn btn-sm btn-outline-danger content_action_button"
        type="button"
        data-bs-toggle="modal"
        data-bs-target={`#${idModal}`}
        aria-label={`Eliminar contenido ${id}`}
      >
        <i className="bx bx-trash content_action_icon" aria-hidden="true" />
      </button>

      <article className="modal" tabIndex="-1" id={idModal}>
        <div className="modal-dialog">
          <form className="modal-content" onSubmit={handleSubmit}>
            <header className="modal-header border-0">
              <h4 className="modal-title w-100 text-center text-danger">
                Eliminar contenido
              </h4>
            </header>

            <section className="modal-body text-center">
              <p>¿Confirma eliminar el contenido con número de registro {id}?</p>
            </section>

            <footer className="modal-footer">
              <button
                type="button"
                className="btn btn-secondary"
                data-bs-dismiss="modal"
              >
                Cancelar
              </button>
              <button type="submit" className="btn btn-outline-danger">
                Eliminar
              </button>
            </footer>
          </form>
        </div>
      </article>
    </>
  );
}

export default ModalDelete;
