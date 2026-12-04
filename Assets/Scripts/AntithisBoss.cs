
using UnityEngine;
using System.Collections;

public class AntithisBoss : BaseBoss
{
	Rigidbody2D rb;

	float walk_speed = 5f;
	float jump_force = 17f;
	float hp = 35;

	int shots = 0;
	float shotWait = 0.35f;
	bool shooting = false;

	BoxCollider2D boxcollider;
	bool ground_touch = false;

	bool has = false;
	SpriteRenderer spr;

	public Sprite[] bull_sprs;
	public Sprite[] bull_sprs2;
	public Sprite[] bull_sprs3;

	float dash_speed = 14f;
	float dash_duration = 1.4f;
	float dash_direction;
	bool dashing = false;

	int rain_phase = 0;
	int rain_wave = 0;

	float rain_timer = 0f;
	float rain_interval = 1.2f;

	int rain_columns = 4;
	float rain_width = 5f;
	float rain_height = 8f;

	bool[] dangerous_columns;

	[SerializeField] AudioClip myMusic;
	[SerializeField] GameObject audSource;

	int curved_wave = 0;
	int curved_phase = 0;

	int curved_columns = 7;
	float curved_interval = 2f;

	Animator anim;
	Transform player;
	float jump_direction;

	[SerializeField] GameObject bullet_prefab;

	int jumpDashPhase = 0;

	float jumpDashDirection;
	float jumpDashShotTimer = 0f;
	float jumpDashTrailTimer = 0f;

	float jumpDashJumpSpeed = 4f;
	float jumpDashJumpForce = 16f;

	float jumpDashSpeed = 11f;
	float jumpDashDuration = 0.65f;

	float jumpDashShotInterval = 0.22f;
	float jumpDashTrailInterval = 0.09f;

	public enum BossState {
		Walk,
		Jump,
		Idle,
		BulletThrow,
		SkyDash,
		Dash,
		CurvedRain, JumpDash
	}

	public BossState current_state;
	Transform hitbox_transform;

	float timer;
	bool active=false;

	void Awake() {
		anim = GetComponent<Animator> ();
		boxcollider = GetComponent<BoxCollider2D>();
		audSource.GetComponent<AudioSource> ().clip = myMusic;
		audSource.GetComponent<AudioSource> ().Play ();
	}

	void SwitchState(BossState state) {
		timer = 0;
		has = false;
		current_state = state;
		dashing = false;
		rain_phase = 0;
		rain_wave = 0;

		curved_phase = 0;
		curved_wave = 0;

		jumpDashPhase = 0;
	}

	void FixedUpdate() {
		CheckGround();
	}

	void Start() {
		rb = GetComponent<Rigidbody2D>();
		player = GameObject.FindGameObjectWithTag("Player").transform;

		current_state = BossState.Idle;
		timer = 0;
		spr = GetComponent<SpriteRenderer>();
	}

	public GameObject TNPC;
	public GameObject TNPC2;

	public void IntroCutscene() {
		StartCoroutine (IIntroCutscene ());
	}

	IEnumerator IIntroCutscene() {
		GameObject.FindGameObjectWithTag ("Player").GetComponent<PlayerMovement> ().can_move = false;
		active = false;

		yield return new WaitForSeconds (2f);

		yield return StartCoroutine(TNPC.GetComponent<NPC> ().IAction());
		GameObject.FindGameObjectWithTag ("Player").GetComponent<PlayerMovement> ().can_move = true;

		audSource.GetComponent<AudioSource> ().clip = myMusic;
		audSource.GetComponent<AudioSource> ().Play ();

		active = true;
	}

	IEnumerator IDefeatCutscene() {
		ResetX ();
		GameObject.FindGameObjectWithTag ("Player").GetComponent<PlayerMovement> ().can_move = false;
		SwitchState (BossState.Idle);

		active = false; 

		anim.SetBool("walk", false);
		anim.SetBool("jump", false);
		anim.SetBool("fall", false);
		anim.SetBool("magic", false);
		anim.SetBool("magicw", false);
		anim.SetBool("dash", false);
		anim.SetBool("dashwindup", false);
		anim.SetBool("jump", false);

		yield return new WaitForSeconds (1f);

		yield return StartCoroutine(TNPC2.GetComponent<NPC> ().IAction());

		GameObject.FindGameObjectWithTag("Canv").transform.Find("Fader").GetComponent<Fader>().FadeToRoom("Ending");

		Destroy (GameObject.FindGameObjectWithTag ("Player"));
	}

	void Update()
	{
		if (!active) {
			SwitchState (BossState.Idle);
			return;
		}
		switch (current_state) {
		case BossState.Walk:
			Walk();
			break;

		case BossState.JumpDash:
			JumpDash();
			break;

		case BossState.Jump:
			Jump();
			break;

		case BossState.Idle:
			Idle();
			break;

		case BossState.BulletThrow:
			BulletThrow();
			break;

		case BossState.Dash:
			Dash();
			break;

		case BossState.SkyDash:
			SkyDash();
			break;

		case BossState.CurvedRain:
			CurvedRain();
			break;
		}

	}

	void Walk() {
		anim.SetBool("walk", true);

		float distance = Mathf.Abs(player.position.x - transform.position.x);

		float direction;

		if (distance < 2f) {
			direction = Mathf.Sign(transform.position.x - player.position.x);
		}
		else {
			direction = Mathf.Sign(player.position.x - transform.position.x);
		}

		rb.velocity = new Vector2(walk_speed * direction, rb.velocity.y);

		spr.flipX = direction < 0;

		timer += Time.deltaTime;

		if (timer >= 0.85f || Mathf.Abs(player.position.x - transform.position.x) < 0.2) {
			SwitchState(Crap.Choose<BossState>(BossState.Jump, BossState.BulletThrow, BossState.Dash, BossState.SkyDash, BossState.JumpDash));
			anim.SetBool("walk", false);
		}
	}

	void EnterJump() {
		SwitchState(BossState.Jump);

		jump_direction = Mathf.Sign(player.position.x - transform.position.x);

		rb.velocity = new Vector2(rb.velocity.x, 0);

		rb.AddForce(
			Vector2.up * Random.Range(jump_force - 3, jump_force + 3),
			ForceMode2D.Impulse
		);
	}


	void Jump() {
		if (timer == 0) {
			EnterJump ();
			anim.SetBool("jump", true);
		}

		timer += Time.deltaTime;
		rb.velocity = new Vector2(walk_speed * jump_direction, rb.velocity.y);

		spr.flipX = jump_direction < 0;

		if (rb.velocity.y <= 0) {
			anim.SetBool("jump", false);
			anim.SetBool("fall", true);
		}

		if (ground_touch && rb.velocity.y <= 0) {
			anim.SetBool("fall", false);

			SwitchState(Crap.Choose<BossState>(
				BossState.Walk,
				BossState.Idle,
				BossState.Jump,
				BossState.BulletThrow, BossState.Dash, BossState.SkyDash, BossState.CurvedRain, BossState.JumpDash
			));
		}
	}

	void ResetX() {
		rb.velocity = new Vector2(0, rb.velocity.y);
	}

	void Idle() {
		ResetX ();

		timer += Time.deltaTime;

		if (timer >= 1f) {
			SwitchState(Crap.Choose<BossState> (
				BossState.Walk,
				BossState.Jump,
				BossState.BulletThrow, BossState.Dash, BossState.SkyDash, BossState.CurvedRain, BossState.JumpDash));
		}
	}

	public override void Damage(float _hp) {
		hp -= _hp;

		StartCoroutine(Flash());

		if (hp <= 0) {
			StartCoroutine (IDefeatCutscene ());
		}
	}

	IEnumerator Flash() {
		spr.color = Color.gray;

		yield return new WaitForSeconds(0.1f);

		spr.color = Color.white;
	}

	void BulletThrow() {
		float distance = Mathf.Abs(player.position.x - transform.position.x);

		if (distance < 3f) {
			float direction = Mathf.Sign(transform.position.x - player.position.x);
			rb.velocity = new Vector2(direction * 3f, rb.velocity.y);
		}
		else {
			ResetX();
		}

		timer += Time.deltaTime;
		anim.SetBool ("magicw", true);

		if (timer >= 0.9f && !shooting) {
			anim.SetBool ("magicw", false);
			shooting = true;
			timer = 0;
			shots = 0;
		}

		if (shooting && timer >= shotWait) {
			anim.SetBool ("magicw", false);
			timer = 0;
			shots++;

			BulletShot();

			if (shots >= 11) {
				shooting = false;
				anim.SetBool("magic", false);
				anim.StopPlayback ();
				current_state = Crap.Choose<BossState> (BossState.Jump, BossState.Idle,
					BossState.Dash, BossState.SkyDash, BossState.CurvedRain, BossState.JumpDash);
			}
		}
	}


	void BulletShot() {
		anim.SetBool("magic", true);

		if (player == null) return;

		float baseAngle = Mathf.Atan2(
			player.position.y - transform.position.y,
			player.position.x - transform.position.x
		) * Mathf.Rad2Deg;

		// diffret spread
		int wave = shots - 1;

		int bulletCount = 9 + wave % 2;
		float arc = 75f + wave * 12f;

		Sprite b = Crap.Choose<Sprite>(
			bull_sprs[0], bull_sprs[1],
			bull_sprs[2], bull_sprs[3],
			bull_sprs[4], bull_sprs[5], bull_sprs[6]
		);

		for (int i = 0; i < bulletCount; i++) {
			float angle = baseAngle - arc / 2f
				+ i * (arc / (bulletCount - 1));

			bool misleading = Random.value < 0.4f;

			if (misleading) {
				angle += Random.Range(-100f, 100f);
			}
			else {
				angle += Random.Range(-7f, 7f);
			}

			float radian = angle * Mathf.Deg2Rad;

			Vector2 direction = new Vector2(
				Mathf.Cos(radian),
				Mathf.Sin(radian)
			);

			GameObject bull = Instantiate(bullet_prefab);
			bull.transform.position = transform.position;

			Bullet bullet = bull.GetComponent<Bullet>();
			bullet.dir = direction;
			bullet.rotato = 25f;
			bullet.lifeTime = 10f;
			bullet.speed = Random.Range(3f, 5f);

			bull.GetComponent<SpriteRenderer>().sprite = b;
		}
	}


	void Dash() {

		timer += Time.deltaTime;

		if (timer < 0.7f) {
			if (!has) {
				dash_direction = Mathf.Sign(player.position.x - transform.position.x);
				spr.flipX = dash_direction < 0;
				has = true;
				ResetX ();
			}
			anim.SetBool ("dashwindup", true);
			return;
		}

		if (!dashing) {
			anim.SetBool ("dashwindup", false);
			anim.SetBool ("dash", true);
			dashing = true;
			timer = 0;
		}

		rb.velocity = new Vector2(dash_direction * dash_speed, 0);

		if (timer >= dash_duration) {
			dashing = false;
			ResetX ();
			anim.SetBool("dash", false);
			anim.SetBool("dashwindup", false);

			SwitchState(Crap.Choose<BossState>(
				BossState.BulletThrow,
				BossState.Idle,
				BossState.Jump, BossState.CurvedRain, BossState.SkyDash
			));
		}
	}

	void SkyDash() {
		ResetX();
		anim.SetBool("magic", true);

		timer += Time.deltaTime;

		switch (rain_phase) {

		case 0:
			if (timer >= 0.8f) {
				rain_wave = 0;
				rain_phase = 1;
				timer = 0;

				StartRainWave();
			}
			break;

			//wait
		case 1:
			if (timer >= rain_interval) {
				rain_wave++;

				if (rain_wave >= 4) {
					rain_phase = 0;
					anim.SetBool("magic", false);

					SwitchState(Crap.Choose<BossState>(
						BossState.Walk,
						BossState.Jump,
						BossState.Idle,
						BossState.BulletThrow, BossState.CurvedRain, BossState.JumpDash
					));
				}
				else {
					timer = 0;
					StartRainWave();
				}
			}
			break;
		}
	}

	void StartRainWave() {
		dangerous_columns = new bool[rain_columns];

		for (int i = 0; i < rain_columns; i++) {
			dangerous_columns[i] = Random.value < 0.6f;
		}

		// make sure at least 1
		bool anyDanger = false;

		for (int i = 0; i < rain_columns; i++) {
			if (dangerous_columns[i]) {
				anyDanger = true;
				break;
			}
		}

		if (!anyDanger) {
			dangerous_columns[Random.Range(0, rain_columns)] = true;
		}

		SpawnRainWave();
	}
	void SpawnRainWave() {
		float left = player.position.x - 6f;

		Sprite b = Crap.Choose<Sprite>(
			bull_sprs2[0],
			bull_sprs2[1],
			bull_sprs2[2],
			bull_sprs2[3],
			bull_sprs2[4]
		);

		for (int i = 0; i < rain_columns; i++) {
			float x = left + i * rain_width;

			bool dangerous = dangerous_columns[i];

			for (int j = 0; j < 5; j++) {
				GameObject bull = Instantiate(bullet_prefab);

				bull.transform.position = new Vector2(
					x,
					player.position.y + rain_height + j * 0.9f
				);

				SpriteRenderer sr = bull.GetComponent<SpriteRenderer>();
				sr.sprite = b;

				if (dangerous) {
					Bullet bullet = bull.GetComponent<Bullet>();

					float horizontal = Random.Range(-0.2f, 0.2f);

					bullet.dir = new Vector2(horizontal, -1f).normalized;
					bullet.speed = 4f;
					bullet.lifeTime = 10f;
				}
				else {
					Bullet bullet = bull.GetComponent<Bullet>();

					float horizontal = Random.Range(-0.2f, 0.2f);

					bullet.dir = new Vector2(horizontal, -1f).normalized;
					bullet.lifeTime = 10f;
					bullet.speed = 2f;
				}
			}
		}
	}
	void CheckGround() {
		RaycastHit2D raycast_hit = Physics2D.BoxCast(
			boxcollider.bounds.center,
			boxcollider.bounds.size,
			0f,
			Vector2.down,
			0.1f
		);

		ground_touch = raycast_hit.collider != null;
	}

	void CurvedRain() {
		ResetX();

		timer += Time.deltaTime;
		anim.SetBool ("magic", true);

		switch (curved_phase) {

		case 0:
			if (timer >= 0.8f) {
				curved_wave = 0;
				curved_phase = 1;
				timer = 0;

				SpawnCurvedWave();
			}
			break;

		case 1:
			if (timer >= curved_interval) {
				curved_wave++;

				if (curved_wave >= 5) {
					curved_phase = 0;
					anim.SetBool ("magic", false);

					SwitchState(Crap.Choose<BossState>(
						BossState.Walk,
						BossState.Jump,
						BossState.Idle,
						BossState.BulletThrow,
						BossState.SkyDash, BossState.JumpDash
					));
				}
				else {
					timer = 0;
					SpawnCurvedWave();
				}
			}
			break;
		}
	}

	void SpawnCurvedWave() {
		float left = player.position.x - 7f;

		Sprite b = Crap.Choose<Sprite>(
			bull_sprs3[0],
			bull_sprs3[1],
			bull_sprs3[2],
			bull_sprs3[3],
			bull_sprs3[4]
		);

		float offset = Random.Range(-1f, 1f);

		for (int i = 0; i < curved_columns; i++) {
			float x = left + i * 2f + offset;

			for (int j = 0; j < 5; j++) {
				GameObject bull = Instantiate(bullet_prefab);

				bull.transform.position = new Vector2(
					x,
					player.position.y + rain_height + j * 0.9f
				);

				Bullet bullet = bull.GetComponent<Bullet>();

				bullet.dir = Vector2.down;
				bullet.speed = Random.Range(3f, 6f);
				bullet.lifeTime = 15f;

				// curvature!
				bullet.angulo = Random.Range(-2f, 2f);

				bull.GetComponent<SpriteRenderer>().sprite = b;
			}
		}
	}

	void JumpDash() {

		// jump  to side
		if (jumpDashPhase == 0) {
			jumpDashDirection = Random.value < 0.5f ? -1f : 1f;

			spr.flipX = jumpDashDirection < 0;

			rb.velocity = new Vector2(
				jumpDashDirection * jumpDashJumpSpeed,
				0
			);

			rb.AddForce(
				Vector2.up * jumpDashJumpForce,
				ForceMode2D.Impulse
			);

			jumpDashShotTimer = 0;
			jumpDashPhase = 1;

			anim.SetBool("jump", true);
		}

		// fire while jump
		else if (jumpDashPhase == 1) {

			jumpDashShotTimer += Time.deltaTime;

			if (rb.velocity.y <= 0) {
				anim.SetBool("jump", false);
				anim.SetBool("fall", true);
			}

			if (jumpDashShotTimer >= jumpDashShotInterval) {
				jumpDashShotTimer = 0;
				JumpDashVolley();
			}

			if (ground_touch && rb.velocity.y <= 0) {

				anim.SetBool("fall", false);

				// target
				jumpDashDirection = Mathf.Sign(
					player.position.x - transform.position.x
				);

				spr.flipX = jumpDashDirection < 0;

				jumpDashPhase = 2;

				timer = 0;
				jumpDashTrailTimer = 0;

				anim.SetBool("dash", true);
			}
		}

		// jump & leave bullet trail
		else if (jumpDashPhase == 2) {

			timer += Time.deltaTime;
			jumpDashTrailTimer += Time.deltaTime;

			rb.velocity = new Vector2(
				jumpDashDirection * jumpDashSpeed,
				0
			);

			if (jumpDashTrailTimer >= jumpDashTrailInterval) {
				jumpDashTrailTimer = 0;
				SpawnDashTrail();
			}

			if (timer >= jumpDashDuration) {

				anim.SetBool("dash", false);

				jumpDashPhase = 0;

				SwitchState(Crap.Choose<BossState>(
					BossState.Walk,
					BossState.Jump,
					BossState.Idle,
					BossState.BulletThrow,
					BossState.SkyDash
				));
			}
		}
	}

	void JumpDashVolley() {

		Sprite b = Crap.Choose<Sprite>(
			bull_sprs2[0],
			bull_sprs2[1],
			bull_sprs2[2],
			bull_sprs2[3],
			bull_sprs2[4]
		);

		int count = 3;
		float arc = 40f;

		for (int i = 0; i < count; i++) {

			float angle = -90f - arc / 2f
				+ i * (arc / (count - 1));

			angle += Random.Range(-5f, 5f);

			float radian = angle * Mathf.Deg2Rad;

			Vector2 direction = new Vector2(
				Mathf.Cos(radian),
				Mathf.Sin(radian)
			);

			GameObject bull = Instantiate(bullet_prefab);

			bull.transform.position = transform.position;

			Bullet bullet = bull.GetComponent<Bullet>();

			bullet.dir = direction;
			bullet.speed = Random.Range(4f, 5.5f);
			bullet.lifeTime = 6f;

			bull.GetComponent<SpriteRenderer>().sprite = b;
		}
	}

	void SpawnDashTrail() {

		Sprite b = Crap.Choose<Sprite>(
			bull_sprs2[0],
			bull_sprs2[1],
			bull_sprs2[2],
			bull_sprs2[3],
			bull_sprs2[4]
		);

		int count = 2;

		for (int i = 0; i < count; i++) {

			float vertical = Random.Range(-0.4f, 0.4f);

			Vector2 direction = new Vector2(
				-jumpDashDirection,
				vertical
			).normalized;

			GameObject bull = Instantiate(bullet_prefab);

			bull.transform.position = transform.position
				+ new Vector3(-jumpDashDirection * 0.5f, 0, 0);

			Bullet bullet = bull.GetComponent<Bullet>();

			bullet.dir = direction;
			bullet.speed = Random.Range(4f, 6f);
			bullet.lifeTime = 4f;

			bull.GetComponent<SpriteRenderer>().sprite = b;
		}
	}
}
