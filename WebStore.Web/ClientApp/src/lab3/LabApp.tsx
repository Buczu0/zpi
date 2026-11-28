import { useEffect, useState } from 'react'
import { ProductLists } from './ProductLists'
import { ArrowGallery, ThumbnailGallery } from './Galleries'
import { ChildVisibility, Counter, LinkSelection, NameReveal, QuestionExercise } from './StateExercises'
import './lab.css'

const exercises = [
  { id: 'produkty', number: '1–2', title: 'Lista produktów', description: 'Porównaj warianty i nadaj liście nazwę, aby zobaczyć produkty.', View: ProductLists },
  { id: 'imie', number: '3', title: 'Imię i nazwisko', description: 'Wyświetl tekst po kliknięciu przycisku.', View: NameReveal },
  { id: 'linki', number: '4–5', title: 'Wybór linków', description: 'Zaznacz pozycje w obu trybach. Kliknięcie zostawia Cię w tym widoku.', View: LinkSelection },
  { id: 'licznik', number: '6–7', title: 'Licznik', description: 'Zwiększaj lub zmniejszaj wartość o jeden albo dwa.', View: Counter },
  { id: 'galeria', number: '8', title: 'Galeria ze strzałkami', description: 'Przejrzyj trzy zdjęcia i sprawdź oba krańce galerii.', View: ArrowGallery },
  { id: 'komponent', number: '9–10', title: 'Pokaż i ukryj', description: 'Pokaż komponent potomny, a następnie ukryj go jego własnym przyciskiem.', View: ChildVisibility },
  { id: 'pytanie', number: '11', title: 'Pytanie Tak/Nie', description: 'Otwórz pytanie i zobacz, jak odpowiedź zmienia widok nadrzędny.', View: QuestionExercise },
  { id: 'miniatury', number: '12', title: 'Galeria miniatur', description: 'Wybierz miniaturę, aby zobaczyć większe zdjęcie.', View: ThumbnailGallery },
] as const

const currentExercise = () => exercises.find(item => '#' + item.id === window.location.hash) ?? exercises[0]

export function LabApp() {
  const [exercise, setExercise] = useState(currentExercise)
  useEffect(() => {
    document.title = 'Pracownia React · WebStore'
    const onHashChange = () => setExercise(currentExercise())
    window.addEventListener('hashchange', onHashChange)
    return () => window.removeEventListener('hashchange', onHashChange)
  }, [])
  const { View } = exercise

  return (
    <div className="lab-page">
      <header className="lab-header">
        <a className="lab-brand" href="/">WebStore<span>.</span></a>
        <a className="lab-home" href="/">← Strona główna</a>
      </header>
      <main className="lab-main">
        <div className="lab-hero">
          <div className="lab-hero-inner">
            <p className="lab-course">Laboratorium 3</p>
            <h1>Pracownia React</h1>
            <p>Komponenty, stan i zdarzenia w praktyce.</p>
          </div>
          <div className="lab-hero-art" aria-hidden="true">
            <span>{'{'}</span><i /><span>{'}'}</span>
          </div>
        </div>
        <div className="lab-workspace">
          <nav className="lab-nav" aria-label="Ćwiczenia Lab3">
            <h2>Ćwiczenia</h2>
            <ul>
              {exercises.map(item => (
                <li key={item.id}>
                  <a href={'#' + item.id} aria-current={item.id === exercise.id ? 'location' : undefined}>
                    <span className="lab-nav-number" aria-label={'Zadanie ' + item.number}>{item.number}</span>
                    <span>{item.title}</span>
                  </a>
                </li>
              ))}
            </ul>
          </nav>
          <section className="lab-exercise" aria-labelledby="lab-exercise-title">
            <header className="lab-exercise-heading">
              <h2 id="lab-exercise-title">{exercise.title}</h2>
              <p>{exercise.description}</p>
            </header>
            <View key={exercise.id} />
          </section>
        </div>
      </main>
    </div>
  )
}
