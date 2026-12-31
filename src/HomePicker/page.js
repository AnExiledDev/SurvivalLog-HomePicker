// The second step of the game's character screen (SelectPeople.html): pick a survivor, press start, pick a home. The
// plugin runs this inside that screen's frame and hands it the data with init. Starting a run sends the home to the
// plugin first, and the start button is only pressed once the plugin answers with go.
(function () {
  'use strict';

  if (window.__slhome) return;

  const PREFIX = 'slmod|home|';
  const ID = 'slhome';
  const ANSWER_MS = 4000;
  const BUTTONS = '.right-content-wrapper > .btn-container';

  // The game's pictures of each home without the survivor in front. "at" is the part a narrow card shows.
  const PICTURES = {
    1: { src: 'BackGround02_bg.webp', at: '78%' },
    2: { src: 'BackGround_Player2_bg.webp', at: '88%' },
    3: { src: 'BackGround_Player3_bg.webp', at: '72%' },
    4: { src: 'BackGround_Player4_bg.webp', at: '80%' },
    101: { src: '../../Res/MapPoint/BeaconIsland.webp', at: '74%' }
  };

  const STYLE = `
#slhome { position: fixed; inset: 0; z-index: 205; display: flex; align-items: center; justify-content: center; background: rgba(6, 5, 5, 0.72); animation: slhomeIn 0.2s ease-out both; }
#slhome .slhome-panel { width: 1340px; max-width: 96vw; padding: 36px 40px 32px; background: linear-gradient(160deg, var(--panel-tint-a), var(--panel-tint-b) 55%, var(--panel-tint-c)), #14120f; border: 1px solid rgba(236, 220, 190, 0.14); border-radius: 2px; box-shadow: 0 32px 72px rgba(0, 0, 0, 0.6), inset 0 1px 0 rgba(255, 236, 200, 0.07); animation: slhomeRise 0.28s cubic-bezier(0.2, 0.8, 0.25, 1) both; }
#slhome .slhome-who { font-size: 13px; letter-spacing: 4px; color: var(--accent-color); margin-bottom: 6px; }
#slhome .slhome-title { font-size: 32px; font-weight: 300; letter-spacing: 4px; color: var(--text-main); padding-bottom: 14px; margin-bottom: 24px; border-bottom: 1px solid var(--hairline); }
#slhome .slhome-homes { display: grid; grid-template-columns: repeat(5, 1fr); gap: 16px; }
#slhome .slhome-card { position: relative; display: flex; flex-direction: column; min-width: 0; padding: 8px 8px 16px; background: linear-gradient(170deg, var(--photo-paper-a), var(--photo-paper-b)); border-radius: 2px; box-shadow: 0 8px 20px rgba(0, 0, 0, 0.4); cursor: pointer; transition: transform 0.18s cubic-bezier(0.2, 0.8, 0.3, 1); }
#slhome .slhome-card:hover, #slhome .slhome-card.is-on { transform: translateY(-5px); }
#slhome .slhome-card::after { content: ''; position: absolute; inset: 0; border-radius: inherit; pointer-events: none; box-shadow: 0 0 0 2px var(--accent-color), 0 0 26px rgba(var(--lamp-rgb), 0.35); opacity: 0; transition: opacity 0.18s; }
#slhome .slhome-card.is-on::after { opacity: 1; }
#slhome .slhome-photo { height: min(350px, 36vh); background-color: #0a0908; background-size: cover; background-repeat: no-repeat; filter: brightness(0.72) saturate(0.85); }
#slhome .slhome-card:hover .slhome-photo, #slhome .slhome-card.is-on .slhome-photo { filter: none; }
#slhome .slhome-name { padding: 14px 6px 0; font-size: 19px; font-weight: 700; line-height: 1.25; color: var(--card-name-hover); }
#slhome .slhome-card.is-on .slhome-name { color: var(--card-name-on); }
#slhome .slhome-about { padding: 6px 6px 0; font-size: 14px; line-height: 1.5; color: var(--card-desc-on); }
#slhome .slhome-own { position: absolute; top: 16px; left: 16px; padding: 3px 10px; font-size: 13px; font-weight: 700; border-radius: 2px; background: var(--accent-color); color: var(--text-on-accent); }
#slhome .slhome-foot { display: flex; justify-content: space-between; align-items: center; margin-top: 28px; }
#slhome .slhome-back { padding: 12px 20px 12px 0; font-size: 18px; letter-spacing: 1px; color: var(--text-sub); cursor: pointer; }
#slhome .slhome-back:hover { color: var(--accent-light); }
#slhome .slhome-start { width: 340px; height: 60px; }
#slhome.is-waiting .slhome-start { opacity: 0.6; }
.endless-theme #slhome .slhome-panel { background: linear-gradient(160deg, var(--panel-tint-a), var(--panel-tint-b) 55%, var(--panel-tint-c)), #0f1217; }
html.quality-low #slhome, html.quality-low #slhome .slhome-panel { animation: none; }
@keyframes slhomeIn { from { opacity: 0; } to { opacity: 1; } }
@keyframes slhomeRise { from { transform: translateY(14px); } to { transform: none; } }
`;

  let data = { own: [], homes: [] };
  let picked = 0;
  let waiting = 0;
  let isStarting = false;

  function send(message) {
    const target = (window.top && window.top.vuplex) || window.vuplex;

    if (target) target.postMessage(PREFIX + message);
  }

  function shownCard() {
    const cards = Array.from(document.querySelectorAll('.menu-list > *'));
    const index = cards.findIndex(card => card.classList.contains('tape-active'));

    return { index, name: index < 0 ? '' : (cards[index].querySelector('h2')?.firstChild?.textContent || '').trim() };
  }

  // With an endless run going, the big button carries that run on, and the small one starts a new run.
  function newRunButton() {
    const buttons = document.querySelector(BUTTONS);

    return buttons && (buttons.querySelector('.secondary-btn') || buttons.querySelector('.action-btn'));
  }

  function make(tag, className, text) {
    const node = document.createElement(tag);

    node.className = className;
    if (text) node.textContent = text;

    return node;
  }

  function close() {
    clearTimeout(waiting);
    waiting = 0;
    document.getElementById(ID)?.remove();
  }

  function pick(home) {
    if (waiting) return;

    picked = home;
    document.querySelectorAll(`#${ID} .slhome-card`).forEach(card => card.classList.toggle('is-on', card.dataset.home === String(home)));
  }

  function start() {
    if (waiting) return;

    document.getElementById(ID).classList.add('is-waiting');
    waiting = setTimeout(() => {
      close();
      send('cancel');
    }, ANSWER_MS);
    send('pick|' + picked);
  }

  function card(home, own) {
    const words = window.__slhomeWords;
    const picture = PICTURES[home];
    const node = make('div', 'slhome-card font-handwriting unity-interactive');
    const photo = make('div', 'slhome-photo');

    node.dataset.home = home;
    photo.style.backgroundImage = `url("${picture.src}")`;
    photo.style.backgroundPosition = picture.at + ' 50%';
    node.append(photo, make('div', 'slhome-name', words['name' + home]), make('div', 'slhome-about', words['about' + home]));
    if (home === own) node.append(make('div', 'slhome-own', words.own));
    node.addEventListener('click', () => pick(home));

    return node;
  }

  function startButton() {
    const node = make('div', 'slhome-start action-btn font-handwriting unity-interactive');
    const face = make('i', 'cta-face');

    face.append(make('i', 'cta-lit'), make('i', 'cta-sheen'));
    node.append(face, make('i', 'cta-halo'), make('div', 'action-btn-cn', window.__slhomeWords.start));
    node.addEventListener('click', start);

    return node;
  }

  function open(own, survivor) {
    const words = window.__slhomeWords;
    const step = make('div', '');
    const panel = make('div', 'slhome-panel');
    const list = make('div', 'slhome-homes');
    const foot = make('div', 'slhome-foot');
    const back = make('div', 'slhome-back font-handwriting unity-interactive', '\u2190 ' + words.back);
    const homes = [own].concat(data.homes.filter(home => home !== own));

    close();
    step.id = ID;
    list.append(...homes.map(home => card(home, own)));
    back.addEventListener('click', () => { if (!waiting) close(); });
    foot.append(back, startButton());
    panel.append(make('div', 'slhome-who font-handwriting', survivor), make('div', 'slhome-title font-handwriting', words.title), list, foot);
    step.append(panel);
    document.body.append(step);
    pick(own);
  }

  // Runs before the game sees the click.
  document.addEventListener('click', event => {
    if (isStarting) return;

    const button = newRunButton();

    if (!button || !button.contains(event.target)) return;

    const { index, name } = shownCard();
    const own = data.own[index];

    if (!own) return;

    event.preventDefault();
    event.stopImmediatePropagation();
    open(own, name);
  }, true);

  window.__slhome = {
    init(next) {
      data = next;
      close();
    },

    go(home) {
      if (!waiting || home !== picked) return;

      close();
      isStarting = true;

      try {
        newRunButton()?.click();
      } finally {
        isStarting = false;
      }
    }
  };

  const style = document.createElement('style');

  style.textContent = STYLE;
  document.head.appendChild(style);
})();
