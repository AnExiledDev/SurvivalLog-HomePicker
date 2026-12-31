// The home choice on the game's character screen (SelectPeople.html): two buttons above the start button. The plugin
// runs this inside that screen's frame and hands it the data with init. Every pick goes back to the plugin at once.
(function () {
  'use strict';

  if (window.__sllighthouse) return;

  const PREFIX = 'slmod|lighthouse|';
  const ID = 'sllh';

  const STYLE = `
#sllh { flex-shrink: 0; width: 100%; height: 40px; margin-bottom: 8px; display: flex; align-items: center; gap: 12px; color: var(--text-main); font-size: 17px; letter-spacing: 1px; white-space: nowrap; }
#sllh .sllh-label { opacity: 0.85; margin-right: 4px; }
#sllh .sllh-home { box-sizing: border-box; height: 34px; min-width: 110px; padding: 0 16px; border: 1.5px solid rgba(var(--accent-rgb), 0.4); background: rgba(0, 0, 0, 0.35); color: inherit; font: inherit; letter-spacing: inherit; cursor: pointer; opacity: 0.75; }
#sllh .sllh-home:hover { opacity: 1; }
#sllh .sllh-home.is-on { opacity: 1; border-color: var(--accent-color); background: rgba(var(--accent-rgb), 0.22); color: var(--accent-light); }
`;

  let data = { canLiveThere: [], lighthouse: false };
  let queued = false;

  function send(verb, payload) {
    const target = (window.top && window.top.vuplex) || window.vuplex;

    if (target) target.postMessage(PREFIX + verb + '|' + payload);
  }

  function pick(lighthouse) {
    data.lighthouse = lighthouse;
    send('home', lighthouse ? '1' : '0');
    draw();
  }

  function shownCharacter() {
    return Array.from(document.querySelectorAll('.menu-list > *')).findIndex(card => card.classList.contains('tape-active') || card.querySelector('.tape-active'));
  }

  function button(name, text, lighthouse) {
    const node = document.createElement('button');

    node.type = 'button';
    node.className = 'sllh-home font-handwriting unity-interactive ' + name;
    node.textContent = text;
    node.addEventListener('click', () => pick(lighthouse));

    return node;
  }

  function build() {
    const row = document.createElement('div');
    const label = document.createElement('span');
    const words = window.__sllighthouseWords;

    row.id = ID;
    row.className = 'font-handwriting';
    label.className = 'sllh-label';
    row.append(label, button('sllh-own', words.own, false), button('sllh-lighthouse', words.lighthouse, true));

    return row;
  }

  function setText(node, text) {
    if (node.textContent !== text) node.textContent = text;
  }

  function draw() {
    queued = false;

    const buttons = document.querySelector('.right-content-wrapper > .btn-container');
    const old = document.getElementById(ID);
    const canPick = buttons && data.canLiveThere[shownCharacter()] && buttons.querySelector('.action-btn');

    if (!canPick) {
      if (old) old.remove();
      return;
    }

    const row = old || build();

    if (row.nextElementSibling !== buttons) buttons.before(row);

    // With an endless run going, the big button carries that run on. Only the other one starts a new run.
    setText(row.querySelector('.sllh-label'), buttons.querySelector('.secondary-btn') ? window.__sllighthouseWords.newRun : window.__sllighthouseWords.home);
    row.querySelector('.sllh-own').classList.toggle('is-on', !data.lighthouse);
    row.querySelector('.sllh-lighthouse').classList.toggle('is-on', data.lighthouse);
  }

  // The screen builds its right page again for every character.
  function queueDraw() {
    if (queued) return;

    queued = true;
    Promise.resolve().then(draw);
  }

  window.__sllighthouse = {
    init(next) {
      const old = document.getElementById(ID);

      data = next;
      if (old) old.remove();
      draw();
    }
  };

  const style = document.createElement('style');

  style.textContent = STYLE;
  document.head.appendChild(style);
  new MutationObserver(queueDraw).observe(document.body, { childList: true, subtree: true, attributes: true, attributeFilter: ['class'] });
})();
