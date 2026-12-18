(function () {
    const modal = document.getElementById('fight-scene-modal');
    if (!modal) return;
    document.body.classList.add('fight-scene-enabled');

    const dialog = modal.querySelector('.fight-modal-panel');
    const closeButtons = modal.querySelectorAll('[data-fight-close]');
    const die = modal.querySelector('[data-fight-die]');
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

    function setModalOpen(open) {
        isOpen = open;
        modal.setAttribute('aria-hidden', open ? 'false' : 'true');
        document.body.classList.toggle('fight-modal-open', open);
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
    document.addEventListener('keydown', function (event) {
        if (isOpen && event.key === 'Escape') setModalOpen(false);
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

    const sceneName = (modal.dataset.storyScene || '').toLowerCase();
    const enemyId = (modal.dataset.enemyId || '').toLowerCase();
    const enemyName = (modal.querySelector('[data-fight-enemy-name]').textContent || '').toLowerCase();
    let enemySpriteFile = 'Cultist.png';
    if (enemyId.indexOf('wolf') !== -1 || (!enemyId && (sceneName.indexOf('wolf') !== -1 || enemyName.indexOf('wolf') !== -1))) enemySpriteFile = 'Wild Wolf.png';
    else if (enemyId.indexOf('goblin') !== -1 || enemyName.indexOf('bandit') !== -1 || enemyName.indexOf('goblin') !== -1) enemySpriteFile = 'Bandit.png';
    else if (enemyId.indexOf('orc') !== -1 || enemyName.indexOf('beast') !== -1 || enemyName.indexOf('orc') !== -1) enemySpriteFile = 'Corrupted Beast.png';
    else if (enemyName.indexOf('king') !== -1 || enemyId.indexOf('king') !== -1) enemySpriteFile = 'Hollow King.png';
    else if (enemyName.indexOf('stalker') !== -1 || enemyId.indexOf('stalker') !== -1) enemySpriteFile = 'Cultist.png';
    setAvatarSprite(enemySprite, enemyFallback, enemySpriteFile);

    const arena = modal.querySelector('.fight-arena');
    let backgroundFile = null;
    if (enemyId.indexOf('wolf') !== -1 || (!enemyId && (sceneName.indexOf('wolf') !== -1 || enemyName.indexOf('wolf') !== -1))) backgroundFile = 'dark forest - wolf.jpg';
    else if (enemyId.indexOf('goblin') !== -1 || enemyName.indexOf('goblin') !== -1 || enemyName.indexOf('bandit') !== -1) backgroundFile = 'Greengrass-Bandit.jpg';
    else if (enemyId.indexOf('stalker') !== -1 || enemyName.indexOf('stalker') !== -1 || enemyName.indexOf('cultist') !== -1) backgroundFile = 'cathedral - cultist.jpg';
    else if (enemyName.indexOf('darkrai') !== -1 || enemyId.indexOf('darkrai') !== -1) backgroundFile = 'ruined castle - darkrai.jpg';
    const backgroundImage = modal.querySelector('[data-fight-background]');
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
            if (die) die.classList.add('is-rolling');
            if (!isD20) setDieFace(10, 'Base roll 10');

            let ticks = 0;
            const animation = window.setInterval(function () {
                ticks += 1;
                if (isD20) setDieFace(Math.floor(Math.random() * 20) + 1, 'Rolling d20');
                if (ticks >= 8) {
                    window.clearInterval(animation);
                    if (die) die.classList.remove('is-rolling');
                    setDieFace(isD20 ? '...' : '10', isD20 ? 'Roll submitted to the server' : 'Base roll 10');
                    window.setTimeout(function () { form.submit(); }, 180);
                }
            }, 70);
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
        setHealth(true, data.PlayerMaxHp, data.PlayerMaxHp);
        setHealth(false, data.EnemyMaxHp, data.EnemyMaxHp);
        const events = data.Events.slice().sort(function (left, right) { return left.Order - right.Order; });
        let index = 0;
        let lastTimestamp = 0;

        function playNext() {
            if (index >= events.length) {
                if (status) status.textContent = data.PlayerWon ? 'Victory - the path forward is clear.' : 'Defeat - the enemy forces you to retreat.';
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
            if (typeof combat.PlayerMaxHp === 'number' && typeof combat.EnemyMaxHp === 'number') {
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
            }
        } catch (error) {
            if (status) status.textContent = 'The combat replay could not be loaded.';
        }
    }

    if (modal.dataset.autoOpen === 'true') setModalOpen(true);
})();
