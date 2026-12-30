import { useState, useEffect, useRef } from "react";
import { API_URL } from "../helpers/config.js";
import BannerTitle from "./BannerTitle.jsx";
import VideoTitle from "./VideoTitle.jsx";
import VideoBannerTitle from "./VideoBannerTitle.jsx";

const VIDEO_FALLBACK_DURATION = 5;
const VIDEO_LOAD_TIMEOUT_MS = 10000;

function MediaPlayer({ programation }) {
  const [mediaFiles, setMediaFiles] = useState([]);
  const [isLoading, setIsLoading] = useState(true);
  const [loadError, setLoadError] = useState(false);
  const [currentIndex, setCurrentIndex] = useState(0);
  const [timeLeft, setTimeLeft] = useState(0);
  const videoRef = useRef(null);
  const intervalRef = useRef(null);
  const loadTimeoutRef = useRef(null);

  // 📍 Fetch multimedia content from API
  useEffect(() => {
    fetch(`${API_URL}/content`)
      .then((response) => {
        if (!response.ok) {
          throw new Error(`La solicitud de contenido falló: ${response.status}`);
        }
        return response.json();
      })
      .then((data) => {
        if (!Array.isArray(data)) {
          throw new Error("La respuesta de contenido no tiene un formato válido.");
        }
        setMediaFiles(data);
      })
      .catch((err) => {
        console.error("Error cargando multimedia:", err);
        setLoadError(true);
      })
      .finally(() => setIsLoading(false));
  }, []);

  // 📍 Management transition
  useEffect(() => {
    clearTimeout(loadTimeoutRef.current);
    clearInterval(intervalRef.current);

    if (mediaFiles.length === 0) return;

    // 🔹 Obtener la hora actual en segundos
    const getCurrentTimeInSeconds = () => {
      const now = new Date();
      return now.getHours() * 3600 + now.getMinutes() * 60 + now.getSeconds();
    };

    // 🔹 Convertir a segundos
    const timeStringToSeconds = (timeStr) => {
      const [hh, mm, ss] = timeStr.split(":").map(Number);
      return hh * 3600 + mm * 60 + ss;
    };

    // 🔹 Verificar si hay un contenido programado en el rango de 40s
    const currentTimeInSeconds = getCurrentTimeInSeconds();
    const scheduledContent = programation.find((item) => {
      const scheduledTimeInSeconds = timeStringToSeconds(item.pcoHoraProgramada);
      return Math.abs(scheduledTimeInSeconds - currentTimeInSeconds) <= 40;
    });

    let newIndex = currentIndex;
    if (scheduledContent) {
      const scheduledIndex = mediaFiles.findIndex(
        (file) => file.ctoIdContenidoPk === scheduledContent.pcoIdContenidoFk
      );
      if (scheduledIndex !== -1) {
        newIndex = scheduledIndex;
      }
    }

    const currentFile = mediaFiles[newIndex];
    let videoElement = null;
    let countdownStarted = false;
    let handleLoadedMetadata = null;
    let handleVideoError = null;

    function startCountdown(seconds) {
      const safeDuration =
        Number.isFinite(seconds) && seconds > 0
          ? Math.ceil(seconds)
          : VIDEO_FALLBACK_DURATION;
      setTimeLeft(safeDuration);

      intervalRef.current = setInterval(() => {
        setTimeLeft((prev) => {
          if (prev <= 1) {
            clearInterval(intervalRef.current);
            intervalRef.current = null;
            setCurrentIndex((prevIndex) => (prevIndex + 1) % mediaFiles.length);
            return 0;
          }
          return prev - 1;
        });
      }, 1000);
    }

    if ([2, 3].includes(currentFile.ctoTipoContenidoFk)) {
      videoElement = videoRef.current;

      if (!videoElement) {
        startCountdown(VIDEO_FALLBACK_DURATION);
      } else {
        const beginVideoCountdown = (duration) => {
          if (countdownStarted) return;
          countdownStarted = true;
          clearTimeout(loadTimeoutRef.current);
          videoElement.removeEventListener("loadedmetadata", handleLoadedMetadata);
          videoElement.removeEventListener("error", handleVideoError);
          startCountdown(duration);
        };
        handleLoadedMetadata = () => {
          beginVideoCountdown(videoElement.duration);
          videoElement
            .play()
            .catch((err) => console.error("Reproducción bloqueada:", err));
        };
        handleVideoError = () => {
          console.error("No se pudo cargar el video:", videoElement.error);
          beginVideoCountdown(VIDEO_FALLBACK_DURATION);
        };

        videoElement.addEventListener("loadedmetadata", handleLoadedMetadata);
        videoElement.addEventListener("error", handleVideoError);
        videoElement.src = currentFile.ctoVideo;
        videoElement.load();

        loadTimeoutRef.current = setTimeout(() => {
          console.error("Tiempo agotado al cargar el video.");
          beginVideoCountdown(VIDEO_FALLBACK_DURATION);
        }, VIDEO_LOAD_TIMEOUT_MS);
      }
    } else {
      startCountdown(currentFile.ctoDurationBanner || 5);
    }

    return () => {
      clearTimeout(loadTimeoutRef.current);
      clearInterval(intervalRef.current);
      if (videoElement) {
        if (handleLoadedMetadata) {
          videoElement.removeEventListener("loadedmetadata", handleLoadedMetadata);
        }
        if (handleVideoError) {
          videoElement.removeEventListener("error", handleVideoError);
        }
      }
    };
  }, [currentIndex, mediaFiles, programation]);

  // 📍 Archivo actual
  const currentFile = mediaFiles[currentIndex];

  if (isLoading) {
    return (
      <div className="flex_center h-100" aria-live="polite">
        <h2 className="text-center text_gradient">Cargando...</h2>
      </div>
    );
  }

  if (loadError) {
    return (
      <div className="flex_center h-100" role="alert">
        <h2 className="text-center text_gradient">
          No se pudo cargar el contenido.
        </h2>
      </div>
    );
  }

  if (mediaFiles.length === 0) {
    return (
      <div className="flex_center h-100" aria-live="polite">
        <h2 className="text-center text_gradient">
          No hay contenido disponible para reproducir.
        </h2>
      </div>
    );
  }

  return (
    <>
      <div className="flex_center timeleft">{timeLeft}s</div>
      <article className="media_player text-center">
        <header className="content_header flex_center">
          <h2 className="text_gradient">{currentFile.ctoTitulo}</h2>
        </header>
        <section className="content_body">
          {currentFile.ctoTipoContenidoFk === 1 ? (
            <BannerTitle file={currentFile} />
          ) : currentFile.ctoTipoContenidoFk === 2 ? (
            <VideoTitle
              file={currentFile}
              videoRef={videoRef}
              currentIndex={currentIndex}
            />
          ) : (
            <VideoBannerTitle
              file={currentFile}
              videoRef={videoRef}
              currentIndex={currentIndex}
            />
          )}
        </section>
      </article>
    </>
  );
};

export default MediaPlayer;