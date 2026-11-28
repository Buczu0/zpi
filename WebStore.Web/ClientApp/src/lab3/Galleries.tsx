import { useState } from 'react'
import morskieOko from './photos/morskie-oko.jpg'
import przedniStaw from './photos/przedni-staw.jpg'
import giewont from './photos/giewont.jpg'

const photos = [
  {
    src: morskieOko,
    title: 'Morskie Oko',
    alt: 'Morskie Oko u stóp tatrzańskich szczytów',
    author: 'Jkolo95',
    source: 'https://commons.wikimedia.org/wiki/File:Tatry_-_Morskie_Oko.jpg',
    license: 'CC BY 3.0',
    licenseUrl: 'https://creativecommons.org/licenses/by/3.0/',
  },
  {
    src: przedniStaw,
    title: 'Przedni Staw Polski',
    alt: 'Przedni Staw Polski i schronisko w Dolinie Pięciu Stawów',
    author: 'Cybularny',
    source: 'https://commons.wikimedia.org/wiki/File:2020_Dolina_Pi%C4%99ciu_Staw%C3%B3w_Polskich,_5.jpg',
    license: 'CC0 1.0',
    licenseUrl: 'https://creativecommons.org/publicdomain/zero/1.0/',
  },
  {
    src: giewont,
    title: 'Giewont',
    alt: 'Grzbiet Giewontu widziany od wschodu',
    author: 'Marek Ślusarczyk',
    source: 'https://commons.wikimedia.org/wiki/File:Giewont_from_the_East,_Tatry,_Poland.jpg',
    license: 'CC BY 3.0',
    licenseUrl: 'https://creativecommons.org/licenses/by/3.0/',
  },
]

type Photo = (typeof photos)[number]

function PhotoView({ photo }: { photo: Photo }) {
  return (
    <figure className="lab-photo">
      <img src={photo.src} alt={photo.alt} />
      <figcaption>
        <strong>{photo.title}</strong>
        <span><a href={photo.source}>{photo.author}</a> · <a href={photo.licenseUrl}>{photo.license}</a></span>
      </figcaption>
    </figure>
  )
}

export function ArrowGallery() {
  const [gallery, setGallery] = useState({ index: 0, message: '' })
  function move(step: number) {
    setGallery(current => {
      const index = current.index + step
      if (index < 0) return { ...current, message: 'To pierwsze zdjęcie w galerii.' }
      if (index >= photos.length) return { ...current, message: 'To ostatnie zdjęcie w galerii.' }
      return { index, message: '' }
    })
  }
  return (
    <div className="lab-arrow-gallery">
      <PhotoView photo={photos[gallery.index]} />
      <div className="lab-gallery-controls">
        <button className="lab-button lab-button-light" type="button" onClick={() => move(-1)}>← Poprzednie</button>
        <span className="lab-position">{gallery.index + 1} / {photos.length}</span>
        <button className="lab-button lab-button-light" type="button" onClick={() => move(1)}>Następne →</button>
      </div>
      <p className="lab-gallery-message" role="status">{gallery.message}</p>
    </div>
  )
}

export function ThumbnailGallery() {
  const [selected, setSelected] = useState<number | null>(null)
  return (
    <div className="lab-thumbnail-gallery">
      <ul className="lab-thumbnails" aria-label="Miniatury zdjęć">
        {photos.map((photo, index) => (
          <li key={photo.src}>
            <button type="button" aria-pressed={index === selected} onClick={() => setSelected(index)}>
              <img src={photo.src} alt={photo.alt} />
              <span>{photo.title}</span>
            </button>
          </li>
        ))}
      </ul>
      <div className="lab-photo-preview" aria-label="Podgląd zdjęcia">
        {selected === null
          ? <p className="lab-empty">Wybierz miniaturę, aby wyświetlić zdjęcie.</p>
          : <PhotoView photo={photos[selected]} />}
      </div>
    </div>
  )
}
