(function () {
    const modal = document.getElementById('fight-scene-modal');
    if (!modal) return;
    document.body.classList.add('fight-scene-enabled');

    const dialog = modal.querySelector('.fight-modal-panel');
    const closeButtons = modal.querySelectorAll('[data-fight-close]');
    const closeButton = modal.querySelector('.fight-modal-close');
    const reopenButton = document.querySelector('[data-fight-reopen]');
    const dieImage = modal.querySelector('[data-fight-die-image]');
    const dieFallback = modal.querySelector('[data-fight-die-fallback]');
    const diceCaption = modal.querySelector('[data-fight-dice-caption]');
    const status = modal.querySelector('[data-fight-status]');
    const playerCombatant = modal.querySelector('[data-fight-player]');
    const enemyCombatant = modal.querySelector('[data-fight-enemy]');
    const playerSprite = modal.querySelector('[data-fight-player-sprite]');
    const playerFallback = modal.querySelector('[data-fight-player-fallback]');
    const enemySprite = modal.querySelector('[data-fight-enemy-sprite]');
    const enemyFallback = modal.querySelector('[data-fight-enemy-fallback]');
    const playerDamage = modal.querySelector('[data-fight-player-damage]');
    const enemyDamage = modal.querySelector('[data-fight-enemy-damage]');
    let lastFocusedElement = null;
    let isOpen = false;
    let canClose = modal.dataset.hasPendingCombat !== 'true' && modal.dataset.hasCombatResult !== 'true';

    function setCanClose(allowed) {
        canClose = allowed;
        if (closeButton) closeButton.disabled = !allowed;
    }

    setCanClose(canClose);

    function setModalOpen(open) {
        if (!open && !canClose) return;
        isOpen = open;
        modal.setAttribute('aria-hidden', open ? 'false' : 'true');
        document.body.classList.toggle('fight-modal-open', open);
        if (reopenButton) reopenButton.hidden = open;
        if (open) {
            lastFocusedElement = document.activeElement;
            dialog.focus();
        } else if (lastFocusedElement && typeof lastFocusedElement.focus === 'function') {
            lastFocusedElement.focus();
        }
    }

    closeButtons.forEach(function (button) {
        button.addEventListener('click', function () { setModalOpen(false); });
    });
    if (reopenButton) {
        reopenButton.addEventListener('click', function () { setModalOpen(true); });
    }
    document.addEventListener('keydown', function (event) {
        if (isOpen && canClose && event.key === 'Escape') setModalOpen(false);
    });

    function setDieFace(face, caption) {
        if (dieFallback) dieFallback.textContent = String(face);
        if (diceCaption && caption) diceCaption.textContent = caption;

        const numericFace = Number(face);
        if (!dieImage || !Number.isInteger(numericFace) || numericFace < 1 || numericFace > 20) {
            if (dieImage) dieImage.hidden = true;
            if (dieFallback) dieFallback.hidden = false;
            return;
        }

        const filename = numericFace === 1
            ? 'BASE DICE - Copy.png'
            : 'BASE DICE - Copy (' + numericFace + ').png';
        const imagePath = '/images/dices/' + encodeURIComponent(filename);
        dieImage.dataset.face = String(numericFace);
        dieImage.hidden = true;
        if (dieFallback) dieFallback.hidden = false;
        dieImage.onload = function () {
            if (dieImage.dataset.face !== String(numericFace)) return;
            dieImage.hidden = false;
            if (dieFallback) dieFallback.hidden = true;
        };
        dieImage.onerror = function () {
            if (dieImage.dataset.face !== String(numericFace)) return;
            dieImage.hidden = true;
            if (dieFallback) dieFallback.hidden = false;
        };
        dieImage.src = imagePath;
    }

    setDieFace(10, 'Ready to roll');

    function setAvatarSprite(image, fallback, filename) {
        if (!image || !filename) return;
        image.addEventListener('load', function () {
            image.hidden = false;
            if (fallback) fallback.hidden = true;
        }, { once: true });
        image.addEventListener('error', function () {
            image.hidden = true;
            if (fallback) fallback.hidden = false;
        }, { once: true });
        image.src = '/images/combat/' + filename.split('/').map(encodeURIComponent).join('/');
    }

    const weaponId = (modal.dataset.weaponId || '').toLowerCase();
    const heroSprites = {
        'unarmed': 'Main holding nothing.png',
        'rusty-sword-1': 'Main Character hold rusted.png',
        'iron-dagger-1': 'Main Character holds dagger.png'
    };
    let heroSprite = heroSprites[weaponId];
    if (!heroSprite && weaponId.indexOf('dagger') !== -1) heroSprite = 'Main Character holds dagger.png';
    if (!heroSprite && weaponId.indexOf('bow') !== -1) heroSprite = 'Main Character Hold Bow.png';
    if (!heroSprite && weaponId.indexOf('staff') !== -1) heroSprite = 'Main Characer Hold staff.png';
    if (!heroSprite && weaponId.indexOf('club') !== -1) heroSprite = 'Main Character hold Club.png';
    if (!heroSprite && weaponId.indexOf('axe') !== -1) heroSprite = 'Main Character hold long axe.png';
    if (!heroSprite && weaponId.indexOf('sword') !== -1) heroSprite = 'Main character hold sword.png';
    setAvatarSprite(playerSprite, playerFallback, heroSprite || 'Main holding nothing.png');

    const enemyId = (modal.dataset.enemyId || '').toLowerCase();
    const enemyPresentations = {
        'wild-wolf-1': { sprite: 'Wild Wolf.png', background: 'dark forest - wolf.jpg' },
        'bandit-1': { sprite: 'Bandit.png', background: 'Greengrass-Bandit.jpg' },
        'cultist-1': { sprite: 'Cultist.png', background: 'cathedral - cultist.jpg' },
        'corrupted-beast-1': { sprite: 'Corrupted Beast.png' },
        'hollow-king-1': { sprite: 'Hollow King.png' }
    };
    const enemyPresentation = enemyPresentations[enemyId];
    if (enemyFallback) {
        enemyFallback.textContent = modal.querySelector('[data-fight-enemy-name]').textContent || 'Enemy';
    }
    if (enemyPresentation) {
        setAvatarSprite(enemySprite, enemyFallback, enemyPresentation.sprite);
    } else if (enemyFallback) {
        enemySprite.hidden = true;
        enemyFallback.hidden = false;
    }

    const backgroundImage = modal.querySelector('[data-fight-background]');
    const backgroundFile = enemyPresentation && enemyPresentation.background;
    if (backgroundImage && backgroundFile) {
        backgroundImage.onload = function () { backgroundImage.hidden = false; };
        backgroundImage.onerror = function () {
            backgroundImage.hidden = true;
            if (status) status.textContent = 'The scene background could not be loaded.';
        };
        backgroundImage.src = '/images/fighting%20background/' + encodeURIComponent(backgroundFile);
    }

    const playerAttackLabel = modal.querySelector('[data-fight-player-attack]');
    const enemyAttackLabel = modal.querySelector('[data-fight-enemy-attack]');
    if (playerAttackLabel) playerAttackLabel.textContent = 'Hero - ATK ' + (modal.dataset.playerAttack || '--');
    if (enemyAttackLabel) enemyAttackLabel.textContent = 'Enemy - ATK ' + (modal.dataset.enemyAttack || '--');

    modal.querySelectorAll('[data-fight-roll]').forEach(function (form) {
        form.addEventListener('submit', function (event) {
            event.preventDefault();
            const button = form.querySelector('button[type="submit"]');
            if (button && button.disabled) return;
            if (button) button.disabled = true;
            const isD20 = form.dataset.fightRoll === 'd20';
            setModalOpen(true);
            if (status) status.textContent = isD20 ? 'The die is rolling...' : 'Steady stance selected. Entering the fight...';
            if (dieImage) dieImage.classList.add('is-rolling');
            if (!isD20) setDieFace(10, 'Base roll 10');

            let ticks = 0;
            const animation = window.setInterval(function () {
                ticks += 1;
                if (isD20) setDieFace(Math.floor(Math.random() * 20) + 1, 'Rolling d20');
                if (ticks >= 12) {
                    window.clearInterval(animation);
                    if (dieImage) dieImage.classList.remove('is-rolling');
                    setDieFace(isD20 ? '...' : '10', isD20 ? 'Roll submitted to the server' : 'Base roll 10');
                    window.setTimeout(function () { form.submit(); }, 180);
                }
            }, 100);
        });
    });

    function formatHp(value, max) {
        return Number(value).toFixed(1).replace(/\.0$/, '') + ' / ' + Number(max).toFixed(1).replace(/\.0$/, '');
    }

    function setHealth(isPlayer, hp, maxHp) {
        const target = isPlayer ? modal.querySelector('[data-fight-player-hp]') : modal.querySelector('[data-fight-enemy-hp]');
        const fill = isPlayer ? modal.querySelector('[data-fight-player-fill]') : modal.querySelector('[data-fight-enemy-fill]');
        const track = isPlayer ? modal.querySelector('[aria-label="Hero health"]') : modal.querySelector('[aria-label="Enemy health"]');
        const safeMax = Number(maxHp) > 0 ? Number(maxHp) : 1;
        const safeHp = Math.max(0, Math.min(safeMax, Number(hp) || 0));
        if (target) target.textContent = formatHp(safeHp, safeMax);
        if (fill) fill.style.width = Math.round(safeHp / safeMax * 100) + '%';
        if (track) track.setAttribute('aria-valuenow', String(safeHp));
    }

    function showAttack(actorIsPlayer, targetIsPlayer, damage) {
        const actor = actorIsPlayer ? playerCombatant : enemyCombatant;
        const target = targetIsPlayer ? playerCombatant : enemyCombatant;
        [playerCombatant, enemyCombatant].forEach(function (combatant) {
            combatant.classList.remove('is-attacking', 'is-hit');
        });
        actor.classList.add('is-attacking');
        const damageLabel = targetIsPlayer ? playerDamage : enemyDamage;
        const damageAmount = Number(damage);
        if (damageLabel) {
            damageLabel.textContent = damageAmount > 0 ? '-' + damageAmount.toFixed(1).replace(/\.0$/, '') : '';
            damageLabel.hidden = damageAmount <= 0;
        }
        window.setTimeout(function () {
            actor.classList.remove('is-attacking');
            target.classList.add('is-hit');
            window.setTimeout(function () { target.classList.remove('is-hit'); }, 320);
        }, 240);
    }

    function describeEvent(event, data) {
        const actor = event.ActorIsPlayer ? data.PlayerName : data.EnemyName;
        const target = event.TargetIsPlayer ? data.PlayerName : data.EnemyName;
        const damage = Number(event.DamageAmount).toFixed(1).replace(/\.0$/, '');
        switch (Number(event.EventType)) {
            case 1: return actor + ' hits ' + target + ' for ' + damage + ' damage.';
            case 2: return target + ' evades ' + actor + "'s attack.";
            case 3: return target + ' is defeated!';
            default: return actor + ' attacks ' + target + '.';
        }
    }

    function playCombat(data) {
        if (!data || !Array.isArray(data.Events)) return;
        const playerName = modal.querySelector('[data-fight-player-name]');
        const enemyName = modal.querySelector('[data-fight-enemy-name]');
        if (playerName) playerName.textContent = data.PlayerName;
        if (enemyName) enemyName.textContent = data.EnemyName;
        if (enemyFallback) enemyFallback.textContent = data.EnemyName;
        if (playerFallback) playerFallback.textContent = data.PlayerName;
        setHealth(true, data.PlayerMaxHp, data.PlayerMaxHp);
        setHealth(false, data.EnemyMaxHp, data.EnemyMaxHp);
        const events = data.Events.slice().sort(function (left, right) { return left.Order - right.Order; });
        let index = 0;
        let lastTimestamp = 0;

        function playNext() {
            if (index >= events.length) {
                if (status) status.textContent = data.PlayerWon ? 'Victory - the path forward is clear.' : 'Defeat - the enemy forces you to retreat.';
                setCanClose(true);
                return;
            }

            const combatEvent = events[index++];
            if (status) status.textContent = describeEvent(combatEvent, data);
            showAttack(combatEvent.ActorIsPlayer, combatEvent.TargetIsPlayer, combatEvent.DamageAmount);
            if (Number(combatEvent.EventType) === 1 || Number(combatEvent.EventType) === 3) {
                setHealth(combatEvent.TargetIsPlayer, combatEvent.TargerCurrentHp, combatEvent.TargetMaxHp);
            }

            const timestamp = Number(combatEvent.Timestamp) || lastTimestamp;
            const delay = Math.min(600, Math.max(120, (timestamp - lastTimestamp) * 180));
            lastTimestamp = timestamp;
            window.setTimeout(playNext, delay);
        }

        playNext();
    }

    const resultData = document.getElementById('fight-combat-data');
    if (resultData) {
        try {
            const combat = JSON.parse(resultData.textContent || '{}');
            if (typeof combat.PlayerMaxHp === 'number' && typeof combat.EnemyMaxHp === 'number' && Array.isArray(combat.Events)) {
                const rollResult = modal.querySelector('[data-fight-roll-result]');
                if (rollResult) {
                    setDieFace(rollResult.dataset.fightRollResult, '');
                    rollResult.textContent = (modal.dataset.combatRollMode || 'Roll') + ' - ' + rollResult.dataset.fightRollResult;
                }
                const multiplierLabel = modal.querySelector('[data-fight-dice-multiplier]');
                if (multiplierLabel) {
                    multiplierLabel.textContent = 'Multiplier: ' + (modal.dataset.combatMultiplier || '1') + 'x';
                }
                if (diceCaption) diceCaption.textContent = (modal.dataset.combatRollMode || 'Roll') + ' - x' + (modal.dataset.combatMultiplier || '1');
                playCombat(combat);
            } else {
                if (status) status.textContent = 'The combat replay data is incomplete.';
                setCanClose(true);
            }
        } catch (error) {
            if (status) status.textContent = 'The combat replay could not be loaded.';
            setCanClose(true);
        }
    }

    if (modal.dataset.autoOpen === 'true') setModalOpen(true);
})();
