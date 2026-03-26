"""
Python Flask Server - 3D Car Racing Game Backend
Oyunning skorlarini va rekordlarini saqlaydi
"""

from flask import Flask, jsonify, request
from flask_cors import CORS
from flask_sqlalchemy import SQLAlchemy
from datetime import datetime
import os

# Flask app yaratish
app = Flask(__name__)
CORS(app)  # Cross-Origin - HTML dan API chaqirish uchun

# Database konfiguratsiya
app.config['SQLALCHEMY_DATABASE_URI'] = 'sqlite:///game_data.db'
app.config['SQLALCHEMY_TRACK_MODIFICATIONS'] = False
db = SQLAlchemy(app)

# Database Modeli - Oyunchi Skor
class GameScore(db.Model):
    __tablename__ = 'game_scores'
    
    id = db.Column(db.Integer, primary_key=True)
    player_name = db.Column(db.String(50), nullable=False)
    position = db.Column(db.Integer, nullable=False)  # 1, 2, 3
    total_time = db.Column(db.Float, nullable=False)  # sekund
    avg_speed = db.Column(db.Float, nullable=False)  # km/h
    lap_times = db.Column(db.String(500), nullable=True)  # lap1,lap2,lap3
    created_at = db.Column(db.DateTime, default=datetime.now)
    
    def to_dict(self):
        return {
            'id': self.id,
            'player_name': self.player_name,
            'position': self.position,
            'total_time': round(self.total_time, 2),
            'avg_speed': round(self.avg_speed, 2),
            'lap_times': self.lap_times,
            'created_at': self.created_at.strftime('%Y-%m-%d %H:%M:%S')
        }

# Database yaratish
with app.app_context():
    db.create_all()

# ============== API ENDPOINTS ==============

# 1. SKOR SAQLASH
@app.route('/api/save-score', methods=['POST'])
def save_score():
    """Oyun tugagach skor saqlaydi"""
    try:
        data = request.json
        
        new_score = GameScore(
            player_name=data.get('player_name', 'Anonymous'),
            position=data.get('position', 1),
            total_time=float(data.get('total_time', 0)),
            avg_speed=float(data.get('avg_speed', 0)),
            lap_times=data.get('lap_times', '')
        )
        
        db.session.add(new_score)
        db.session.commit()
        
        return jsonify({
            'success': True,
            'message': 'Skor saqlandi! ✅',
            'score_id': new_score.id
        }), 201
        
    except Exception as e:
        return jsonify({
            'success': False,
            'message': f'Xato: {str(e)}'
        }), 400

# 2. BARCHA SKORLARNI OLISH (TOP 10)
@app.route('/api/scores', methods=['GET'])
def get_scores():
    """Eng yaxshi 10 ta skorni beradi"""
    try:
        scores = GameScore.query.order_by(
            GameScore.total_time.asc()
        ).limit(10).all()
        
        return jsonify({
            'success': True,
            'count': len(scores),
            'scores': [score.to_dict() for score in scores]
        }), 200
        
    except Exception as e:
        return jsonify({
            'success': False,
            'message': f'Xato: {str(e)}'
        }), 500

# 3. OYUNCHI SKORLARI
@app.route('/api/player-scores/<player_name>', methods=['GET'])
def get_player_scores(player_name):
    """Bitta oyunchi barcha skorlarini beradi"""
    try:
        scores = GameScore.query.filter_by(
            player_name=player_name
        ).order_by(GameScore.created_at.desc()).all()
        
        total_races = len(scores)
        avg_time = sum(s.total_time for s in scores) / total_races if total_races > 0 else 0
        best_time = min(s.total_time for s in scores) if total_races > 0 else 0
        
        return jsonify({
            'success': True,
            'player_name': player_name,
            'total_races': total_races,
            'best_time': round(best_time, 2),
            'avg_time': round(avg_time, 2),
            'scores': [score.to_dict() for score in scores]
        }), 200
        
    except Exception as e:
        return jsonify({
            'success': False,
            'message': f'Xato: {str(e)}'
        }), 500

# 4. REKORD OLISH
@app.route('/api/record', methods=['GET'])
def get_record():
    """Eng tez vaqt rekordini beradi"""
    try:
        record = GameScore.query.order_by(
            GameScore.total_time.asc()
        ).first()
        
        if record:
            return jsonify({
                'success': True,
                'record': record.to_dict()
            }), 200
        else:
            return jsonify({
                'success': False,
                'message': 'Hali rekord yo\'q'
            }), 404
            
    except Exception as e:
        return jsonify({
            'success': False,
            'message': f'Xato: {str(e)}'
        }), 500

# 5. STATISTIKA
@app.route('/api/stats', methods=['GET'])
def get_stats():
    """Umumiy statistika"""
    try:
        total_races = GameScore.query.count()
        unique_players = db.session.query(GameScore.player_name.distinct()).count()
        
        if total_races > 0:
            avg_time = db.session.query(
                db.func.avg(GameScore.total_time)
            ).scalar()
            avg_speed = db.session.query(
                db.func.avg(GameScore.avg_speed)
            ).scalar()
        else:
            avg_time = 0
            avg_speed = 0
        
        return jsonify({
            'success': True,
            'total_races': total_races,
            'unique_players': unique_players,
            'avg_time': round(float(avg_time or 0), 2),
            'avg_speed': round(float(avg_speed or 0), 2)
        }), 200
        
    except Exception as e:
        return jsonify({
            'success': False,
            'message': f'Xato: {str(e)}'
        }), 500

# 6. SKORNI O'CHIRISH
@app.route('/api/score/<int:score_id>', methods=['DELETE'])
def delete_score(score_id):
    """Skorni o'chirish (admin uchun)"""
    try:
        score = GameScore.query.get(score_id)
        
        if not score:
            return jsonify({
                'success': False,
                'message': 'Skor topilmadi'
            }), 404
        
        db.session.delete(score)
        db.session.commit()
        
        return jsonify({
            'success': True,
            'message': 'Skor o\'chirildi ✅'
        }), 200
        
    except Exception as e:
        return jsonify({
            'success': False,
            'message': f'Xato: {str(e)}'
        }), 500

# 7. HEALTH CHECK
@app.route('/api/health', methods=['GET'])
def health():
    """Server ishlaydimi?"""
    return jsonify({
        'status': 'OK ✅',
        'server': 'Python Flask',
        'time': datetime.now().isoformat()
    }), 200

# ============== MAIN ==============
if __name__ == '__main__':
    print("🚀 Python Flask Server O'YINCHILARI SAQLAMOQ UCHUN")
    print("=" * 50)
    print("📍 URL: http://localhost:5000")
    print("📊 API Endpoints:")
    print("   POST   /api/save-score        - Skor saqlash")
    print("   GET    /api/scores            - Top 10 skorlar")
    print("   GET    /api/player-scores/NOM - Oyunchi skorlari")
    print("   GET    /api/record            - Rekord")
    print("   GET    /api/stats             - Statistika")
    print("   DELETE /api/score/ID          - Skorni o'chirish")
    print("   GET    /api/health            - Server sog'lomi")
    print("=" * 50)
    app.run(debug=True, port=5000, host='localhost')
