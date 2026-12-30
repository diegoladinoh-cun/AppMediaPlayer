
function VideoBannerTitle({ file, videoRef, currentIndex }) {
  let activeClass = (file.ctoTextoBanner && file.ctoBanner)
    ? "cont_banner template_rows"
    : "cont_banner";

  return (
    <section className="video_banner_title">
      <div className="video_banner_sidebar">
        <section className={activeClass}>
          {file.ctoBanner != null && (
            <div className="banner_img flex_center cont_background">
              <img
                src={file.ctoBanner}
                alt="Img Banner"
              />
            </div>
          )}

          {file.ctoTextoBanner != null && (
            <div className="banner_text flex_center">
              <p>{file?.ctoTextoBanner}</p>
            </div>
          )}
        </section>
      </div>

      <div className="video_banner_player cont_video cont_background">
        <video
          key={currentIndex}
          ref={videoRef}
          controls
          autoPlay
          loop
          muted>
          <source
            src={file.ctoVideo}
            type="video/mp4"
          />
          Tu navegador no soporta el video.
        </video>
      </div>
    </section>
  )
}

export default VideoBannerTitle