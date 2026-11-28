import { useState } from 'react'

export function NameReveal() {
  const [name, setName] = useState('')
  return (
    <div className="lab-action-panel">
      <p className="lab-result" role="status">{name}</p>
      <button className="lab-button" type="button" onClick={() => setName('Konrad Buczkowski')}>Pokaż imię i nazwisko</button>
    </div>
  )
}

const links = [
  { title: 'Dokumentacja React', address: 'https://react.dev/' },
  { title: 'MDN Web Docs', address: 'https://developer.mozilla.org/' },
  { title: 'Podręcznik TypeScript', address: 'https://www.typescriptlang.org/docs/' },
]

function LinkChoices({ multiple }: { multiple: boolean }) {
  const [selected, setSelected] = useState<string[]>([])
  function select(address: string) {
    setSelected(current => {
      if (!multiple) return [address]
      return current.includes(address) ? current.filter(item => item !== address) : [...current, address]
    })
  }
  return (
    <ul className="lab-link-choices">
      {links.map(link => {
        const isSelected = selected.includes(link.address)
        return (
          <li key={link.address}>
            <button type="button" aria-pressed={isSelected} onClick={() => select(link.address)}>
              <span><strong>{link.title}</strong><small>{new URL(link.address).hostname}</small></span>
              <span className="lab-check" aria-hidden="true">{isSelected && '✓'}</span>
            </button>
          </li>
        )
      })}
    </ul>
  )
}

export function LinkSelection() {
  const [multiple, setMultiple] = useState(true)
  return (
    <>
      <div className="lab-switch" role="group" aria-label="Tryb wyboru linków">
        <button type="button" aria-pressed={multiple} onClick={() => setMultiple(true)}>Wielokrotny</button>
        <button type="button" aria-pressed={!multiple} onClick={() => setMultiple(false)}>Pojedynczy</button>
      </div>
      <div hidden={!multiple}><LinkChoices multiple /></div>
      <div hidden={multiple}><LinkChoices multiple={false} /></div>
    </>
  )
}

export function Counter() {
  const [count, setCount] = useState(0)
  const change = (amount: number) => setCount(value => value + amount)
  return (
    <div className="lab-action-panel lab-counter">
      <p className="lab-count" aria-label="Wartość licznika" aria-live="polite">{count}</p>
      <div className="lab-actions">
        {[1, -1, 2, -2].map(amount => (
          <button className="lab-button lab-button-light" type="button" key={amount} onClick={() => change(amount)}>
            {amount > 0 ? '+' + amount : amount}
          </button>
        ))}
      </div>
    </div>
  )
}

function ChildMessage({ onHide }: { onHide: () => void }) {
  return (
    <div className="lab-child">
      <p>To jest komponent potomny.</p>
      <button className="lab-button lab-button-light" type="button" onClick={onHide}>Ukryj komponent</button>
    </div>
  )
}

export function ChildVisibility() {
  const [shown, setShown] = useState(false)
  return (
    <div className="lab-action-panel">
      <button className="lab-button" type="button" aria-expanded={shown} onClick={() => setShown(true)}>Pokaż komponent</button>
      {shown && <ChildMessage onHide={() => setShown(false)} />}
    </div>
  )
}

function ReactQuestion({ onAnswer }: { onAnswer: (wantsToContinue: boolean) => void }) {
  return (
    <div className="lab-child">
      <p>Czy chcesz dalej uczyć się biblioteki React?</p>
      <div className="lab-actions">
        <button className="lab-button" type="button" onClick={() => onAnswer(true)}>Tak</button>
        <button className="lab-button lab-button-light" type="button" onClick={() => onAnswer(false)}>Nie</button>
      </div>
    </div>
  )
}

export function QuestionExercise() {
  const [shown, setShown] = useState(false)
  const [result, setResult] = useState('')
  function answer(wantsToContinue: boolean) {
    setResult(wantsToContinue ? 'Cieszę się! Idźmy dalej!' : 'Przykro mi, że się męczysz!')
    setShown(false)
  }
  return (
    <div className="lab-action-panel">
      <button className="lab-button" type="button" aria-expanded={shown} onClick={() => setShown(true)}>Pokaż pytanie</button>
      {shown && <ReactQuestion onAnswer={answer} />}
      <p className="lab-result" role="status">{result}</p>
    </div>
  )
}
